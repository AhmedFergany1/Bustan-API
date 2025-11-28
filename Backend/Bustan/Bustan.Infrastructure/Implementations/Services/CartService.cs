using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.CartItems.Queries.Results;
using Bustan.Application.Features.Carts.Queries.Models;
using Bustan.Application.Features.Carts.Queries.Results;
using Bustan.Application.Features.Products.Queries.Models;
using Bustan.Application.Features.Products.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Persistence.Extensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;

        public CartService(IUnitOfWorkRepository unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.CartRepository
                .IsExistByIdAsync(id);
        }

        public async Task ClearCartByUserId(string userId)
        {
            var cart = await _unit.CartRepository.FindAsync(c => c.AppUserId == userId, ["CartItems"]) ??
                throw new NotFoundException("Cart of User", userId);

            foreach (var item in cart.CartItems.ToList())
                _unit.CartItemRepository.Delete(item);

            cart.TotalPrice = 0;
            cart.CartItems.Clear();
            _unit.CartRepository.Update(cart);

            await _unit.CompleteAsync();
        }

        public async Task<CartDto> GetCartWithPaginatedItems(GetCartItemsPaginatedByUserId request)
        {
            var cart = await _unit.CartRepository
                .FindAsync(c => c.AppUserId == request.UserId)
                ?? throw new NotFoundException("Cart of User", request.UserId);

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

            query = (request.OrderField.Trim().ToLower(), request.OrderBy.Trim().ToLower()) switch
            {
                ("name", "asc") => query.OrderBy(ci => ci.Product.Name),
                ("name", "desc") => query.OrderByDescending(ci => ci.Product.Name),

                ("quantity", "asc") => query.OrderBy(ci => ci.Quantity),
                ("quantity", "desc") => query.OrderByDescending(ci => ci.Quantity),

                ("unitprice", "asc") => query.OrderBy(ci => ci.UnitPrice),
                ("unitprice", "desc") => query.OrderByDescending(ci => ci.UnitPrice),

                ("subtotal", "asc") => query.OrderBy(ci => ci.SubTotal),
                ("subtotal", "desc") => query.OrderByDescending(ci => ci.SubTotal),

                ("category", "asc") => query.OrderBy(ci => ci.Product.Category.Name),
                ("category", "desc") => query.OrderByDescending(ci => ci.Product.Category.Name),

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
