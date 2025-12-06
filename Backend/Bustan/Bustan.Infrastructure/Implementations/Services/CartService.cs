using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Features.CartItems.Queries.Results;
using Bustan.Application.Features.Carts.Enums;
using Bustan.Application.Features.Carts.Queries.Models;
using Bustan.Application.Features.Carts.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Persistence.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;
        public CartService(
            IUnitOfWorkRepository unit,
            IMapper mapper,
            ICurrentUserService currentUserService)
        {
            _unit = unit;
            _mapper = mapper;
            _currentUserService = currentUserService;
        }

        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.CartRepository
                .IsExistByIdAsync(id);
        }

        public async Task ClearCartByUserId()
        {
            var userId = _currentUserService.UserId;

            var cart = await _unit.CartRepository
                .FindAsync(c => c.AppUserId == userId, ["CartItems"]) ??
                throw new NotFoundException("CartOfUser", userId);

            foreach (var item in cart.CartItems.ToList())
                _unit.CartItemRepository.Delete(item);

            cart.TotalPrice = 0;
            cart.CartItems.Clear();
            _unit.CartRepository.Update(cart);

            await _unit.CompleteAsync();
        }

        public async Task<CartDto> GetCartWithPaginatedItems(
            GetCartItemsPaginatedByUserId request)
        {
            var userId = _currentUserService.UserId;

            var cart = await _unit.CartRepository
                .FindAsync(c => c.AppUserId == userId)
                ?? throw new NotFoundException("CartOfUser", userId);

            IQueryable<CartItem> query = _unit.CartItemRepository
                .FindAllAsQuarable(c => c.CartId == cart.Id)
                .Include(c => c.Product)
                    .ThenInclude(p => p.Category);

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                query = query.Where(ci =>
                    ci.Product.Name.Contains(request.SearchTerm.Trim()) ||
                    ci.Product.Category.Name.Contains(request.SearchTerm.Trim()));
            }

            query = (request.OrderField) switch
            {
                CartSortField.Name => request.OrderBy == SortDirection.Asc ?
                    query.OrderBy(ci => ci.Product.Name) :
                    query.OrderByDescending(ci => ci.Product.Name),

                CartSortField.Quantity => request.OrderBy == SortDirection.Asc ?
                    query.OrderBy(ci => ci.Quantity) :
                    query.OrderByDescending(ci => ci.Quantity),

                CartSortField.UnitPrice => request.OrderBy == SortDirection.Asc ?
                    query.OrderBy(ci => ci.UnitPrice) :
                    query.OrderByDescending(ci => ci.UnitPrice),

                CartSortField.Subtotal => request.OrderBy == SortDirection.Asc ?
                    query.OrderBy(ci => ci.SubTotal) :
                    query.OrderByDescending(ci => ci.SubTotal),

                CartSortField.Category => request.OrderBy == SortDirection.Asc ?
                    query.OrderBy(ci => ci.Product.Category.Name) :
                    query.OrderByDescending(ci => ci.Product.Category.Name),

                _ => query.OrderByDescending(ci => ci.SubTotal)
            };

            var paginatedItems = await query
                .ProjectTo<CartItemDto>(_mapper.ConfigurationProvider)
                .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            var cleanPaginated = new CartItemsPaginatedResult<CartItemDto>()
            {
                Data = paginatedItems.Data,
                CurrentPage = paginatedItems.CurrentPage,
                TotalCount = paginatedItems.TotalCount,
                TotalPages = paginatedItems.TotalPages,
                PageSize = paginatedItems.PageSize
            };

            return new CartDto
            {
                Id = cart.Id,
                TotalPrice = cart.TotalPrice,
                CartItems = cleanPaginated
            };
        }

    }
}
