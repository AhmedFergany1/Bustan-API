using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Orders.Commands.Models;
using Bustan.Application.Features.Orders.Commands.Results;
using Bustan.Application.Features.Orders.Queries.Models;
using Bustan.Application.Features.Orders.Queries.Results;
using Bustan.Domain.Entities;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IOrderService
    {
        Task<bool> IsExistAsync(string id);
        Task<OrderDetailsDto> AddOrderAsync(AddOrderCommand request);
        Task<Order> UpdateOrderStatusAsync(UpdateOrderStatusCommand command);
        Task<OrderDetailsDto> GetOrderByIdAsync(
            string orderId, string? userId = null);
        Task<PaginatedResult<OrderDto>> GetOrderPaginatedResultAsync(
            GetOrderListPaginatedQuery query);
        Task UploadInvoicePdfAsync(UploadInvoicePdfCommand command);
        Task DeleteOrderAsync(string orderId);
        Task SoftDeleteOrderAsync(string orderId);
    }
}
