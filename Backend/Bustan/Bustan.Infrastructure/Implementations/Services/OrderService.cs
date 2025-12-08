using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Orders.Commands.Dtos;
using Bustan.Application.Features.Orders.Commands.Models;
using Bustan.Application.Features.Orders.Commands.Results;
using Bustan.Application.Features.Orders.Enums;
using Bustan.Application.Features.Orders.Queries.Models;
using Bustan.Application.Features.Orders.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using Bustan.Domain.Enum;
using Bustan.Infrastructure.Persistence.Extensions;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;
        private readonly IProductService _productService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IFileService _fileService;

        public OrderService(
            IUnitOfWorkRepository unit,
            IMapper mapper,
            IProductService productService,
            ICurrentUserService currentUserService,
            IFileService fileService)
        {
            _unit = unit;
            _mapper = mapper;
            _productService = productService;
            _currentUserService = currentUserService;
            _fileService = fileService;
        }

        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.OrderRepository
                .IsExistByIdAsync(id);
        }

        public async Task<OrderDetailsDto> AddOrderAsync(
            AddOrderCommand request)
        {
            var userId = _currentUserService.UserId;

            var appUserId = await _unit.AppUserRepository
                .FindAsync(u => u.Id == userId && !u.IsBlocked) ??
                throw new NotFoundException("User", userId);

            using var transaction = await _unit
                .BeginTransactionAsync();
            try
            {
                var order = new Order
                {
                    Address = request.Address,
                    PhoneNumber = request.PhoneNumber,
                    AppUserId = appUserId.Id,
                    DeliveryFee = request.DeliveryFee,
                };

                decimal totalOrder = await AddOrderItemsToOrderAsync(
                    order, request.OrderItems);

                order.TotalOrder = totalOrder;
                order.FinalOrder = totalOrder + order.DeliveryFee;
                order.Status = OrderStatus.Pending;

                await _unit.OrderRepository.AddAsync(order);
                await _unit.CompleteAsync();

                await transaction.CommitAsync();

                return _mapper.Map<OrderDetailsDto>(order);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        private async Task<decimal> AddOrderItemsToOrderAsync(
            Order order, List<AddOrderItemDto> orderItems)
        {
            decimal totalOrder = 0;

            foreach (var item in orderItems)
            {
                var product = await _unit.ProductRepository
                    .GetByIdAsync(item.ProductId) ??
                    throw new NotFoundException("Product", item.ProductId);

                if (product.InStock < item.Quantity)
                {
                    throw new InsufficientStockException(
                            product.Name,
                            product.InStock,
                            item.Quantity
                        );
                }

                var maxOffer = await _productService
                    .GetMaxOfferAsync(product.Id, product.Category.Id);

                var discountAmount = maxOffer != null
                    ? (product.SellingPrice * maxOffer.Discount / 100m)
                    : 0;

                var unitPrice = product.SellingPrice;
                var finalUnitPrice = unitPrice - discountAmount;

                if (Math.Abs(finalUnitPrice - item.ClientFinalUnitPrice) > 0.01m)
                {
                    throw new PriceChangedException(
                        product.Name, item.ClientFinalUnitPrice, finalUnitPrice);
                }

                var subTotal = unitPrice * item.Quantity;
                var finalSubTotal = finalUnitPrice * item.Quantity;

                totalOrder += finalSubTotal;

                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    OrderId = order.Id,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice,
                    FinalUnitPrice = finalUnitPrice,
                    Discount = maxOffer?.Discount ?? 0,
                    DiscountAmount = discountAmount,
                    SubTotal = subTotal,
                    FinalSubTotal = finalSubTotal
                };

                order.OrderItems.Add(orderItem);
            }
            return totalOrder;
        }

        public async Task<Order> UpdateOrderStatusAsync(
            UpdateOrderStatusCommand command)
        {
            var order = await _unit.OrderRepository
                .FirstOrDefaultAsync(o => o.Id == command.OrderId) ??
                throw new NotFoundException("Order", command.OrderId);

            if (!_currentUserService.IsAdmin)
            {
                var userId = _currentUserService.UserId;
                if (order.AppUserId != userId)
                {
                    throw new UnauthorizedAccessException("Unauthorized");
                }
                if (order.Status != OrderStatus.Pending ||
                   command.NewStatus != OrderStatus.Cancelled)
                {
                    throw new ForbiddenException("NotAllowedToChangeOrderStatus");
                }
            }

            var oldStatus = order.Status;
            var newStatus = command.NewStatus;

            using var transaction = await _unit.BeginTransactionAsync();
            try
            {
                order.Status = newStatus;
                order.UpdatedAt = DateTime.UtcNow;

                foreach (var item in order.OrderItems)
                {
                    var product = item.Product ??
                        throw new NotFoundException("OrderItem", item.Product);

                    if (AffectsInventory(newStatus) && !AffectsInventory(oldStatus))
                    {
                        if (product.InStock < item.Quantity)
                            throw new InsufficientStockException(
                            product.Name,
                            product.InStock,
                            item.Quantity
                        );

                        product.InStock -= item.Quantity;
                        product.SoldQuantity += item.Quantity;
                    }

                    else if (!AffectsInventory(newStatus) && AffectsInventory(oldStatus))
                    {
                        product.InStock += item.Quantity;
                        product.SoldQuantity -= item.Quantity;
                    }

                    _unit.ProductRepository.Update(product);
                }

                _unit.OrderRepository.Update(order);
                await _unit.CompleteAsync();
                await transaction.CommitAsync();

                return order;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private bool AffectsInventory(OrderStatus status)
        {
            return status == OrderStatus.Confirmed ||
                status == OrderStatus.Preparing ||
                status == OrderStatus.Shipped ||
                status == OrderStatus.Delivered;
        }

        public async Task<OrderDetailsDto> GetOrderByIdAsync(
            string orderId, string? userId = null)
        {
            var order = await _unit.OrderRepository.FirstOrDefaultAsync(o =>
                o.Id == orderId &&
                (userId == null || o.AppUserId == userId))
                ?? throw new NotFoundException("Order", orderId);

            return _mapper.Map<OrderDetailsDto>(order);
        }

        public async Task<PaginatedResult<OrderDto>> GetOrderPaginatedResultAsync(
            GetOrderListPaginatedQuery query)
        {
            IQueryable<Order> querableOrder = _unit.OrderRepository
                .FindAllAsQuarable();

            if (!_currentUserService.IsAdmin)
            {
                querableOrder = querableOrder
                    .Where(o => o.AppUserId == _currentUserService.UserId);
            }

            querableOrder = (query.OrderField, query.OrderBy)
                switch
            {
                (OrderSortField.CreatedAt, SortDirection.Asc) =>
                    querableOrder.OrderBy(o => o.OrderDate),

                (OrderSortField.CreatedAt, SortDirection.Desc) =>
                    querableOrder.OrderByDescending(o => o.OrderDate),

                (OrderSortField.TotalAmount, SortDirection.Asc) =>
                    querableOrder.OrderBy(o => o.FinalOrder),

                (OrderSortField.TotalAmount, SortDirection.Desc) =>
                    querableOrder.OrderByDescending(o => o.FinalOrder),

                (OrderSortField.Status, SortDirection.Asc) =>
                    querableOrder.OrderBy(o => o.Status),

                (OrderSortField.Status, SortDirection.Desc) =>
                    querableOrder.OrderByDescending(o => o.Status),

                _ => querableOrder.OrderByDescending(o => o.OrderDate),
            };

            var paginated = await querableOrder
                .ProjectTo<OrderDto>(_mapper.ConfigurationProvider)
                .ToPaginatedListAsync(query.PageNumber, query.PageSize);

            return paginated;
        }

        public async Task UploadInvoicePdfAsync(
            UploadInvoicePdfCommand command)
        {
            var order = await _unit.OrderRepository
                .GetByIdAsync(command.OrderId) ??
                throw new NotFoundException("Order", command.OrderId);

            var fileUrl = await _fileService
                .UploadFileAsync(command.PdfFile, "invoices");

            order.PdfUrl = fileUrl;
            _unit.OrderRepository.Update(order);
            await _unit.CompleteAsync();
        }

        public async Task DeleteOrderAsync(string orderId)
        {
            var order = await _unit.OrderRepository
                .GetByIdAsync(orderId) ??
                throw new NotFoundException("Order", orderId);

            _unit.OrderRepository.Delete(order);
            await _unit.CompleteAsync();
        }
        public async Task SoftDeleteOrderAsync(string orderId)
        {
            var order = await _unit.OrderRepository
                .GetByIdAsync(orderId) ??
                throw new NotFoundException("Order", orderId);

            order.IsDeleted = true;
            _unit.OrderRepository.Update(order);
            await _unit.CompleteAsync();
        }
    }
}
