using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Features.Products.Queries.Results;
using Bustan.Application.Features.WishListProducts.Queries.Results;
using Bustan.Application.Features.WishLists.Enums;
using Bustan.Application.Features.WishLists.Queries.Models;
using Bustan.Application.Features.WishLists.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Persistence.Extensions;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class WishListService : IWishListService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public WishListService(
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
            return await _unit.WishlistProductRepository
                .IsExistByIdAsync(id);
        }

       
        public async Task<WishListProductsDto> GetWishListWithPaginatedItems(
            GetWishListProductsPaginatedQuery request)
        {
            var userId = _currentUserService.UserId;

            var wishList = await _unit.WishlistRepository
                .FindAsync(w => w.AppUserId == userId) ??
                throw new NotFoundException("WishListOfUser", userId);

            IQueryable<WishlistProduct> querableWishListProduct = _unit
                .WishlistProductRepository
                .FindAllAsQuarable(wp => wp.WishlistId == wishList.Id, ["Product"]);

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var searchTerm = request.SearchTerm.Trim();
                querableWishListProduct = querableWishListProduct
                    .Where(wp => wp.Product.Name.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(request.CategoryId))
            {
                querableWishListProduct = querableWishListProduct
                    .Where(p => p.Product.CategoryId == request.CategoryId);
            }

            querableWishListProduct = ApplySorting(querableWishListProduct,
                request.SortField, request.SortDirection);

            var paginated = await querableWishListProduct
                  .ProjectTo<WishlistItemDto>(_mapper.ConfigurationProvider)
                  .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            await ApplyUserOffersAsync(paginated.Data);

            var cleanPaginated = new WishListPaginatedResult<WishlistItemDto>
            {
                TotalCount = paginated.TotalCount,
                TotalPages = paginated.TotalPages,
                CurrentPage = paginated.CurrentPage,
                PageSize = paginated.PageSize,
                Data = paginated.Data,
            };

            var wishListProductsDto = new WishListProductsDto
            {
                Id = wishList.Id,
                AppUserId = userId,
                Items = cleanPaginated
            };

            return wishListProductsDto;
        }

        public async Task ClearWishListByUserId()
        {
            var userId = _currentUserService.UserId;

            var wishList = await _unit.WishlistRepository
                .FindAsync(w => w.AppUserId == userId, ["WishlistProducts"]) ??
                throw new NotFoundException("WishListOfUser", userId);

            foreach (var wish in wishList.WishlistProducts.ToList())
                _unit.WishlistProductRepository.Delete(wish);
            
            wishList.WishlistProducts.Clear();
            _unit.WishlistRepository.Update(wishList);

            await _unit.CompleteAsync();
        }

        private IQueryable<WishlistProduct> ApplySorting(
            IQueryable<WishlistProduct> query, WishlistSortField sortField,
            SortDirection sortDirection)
        {
            return sortField switch
            {
                WishlistSortField.AddedAt => sortDirection == SortDirection.Asc ?
                    query.OrderBy(wp => wp.AddedAt) :
                    query.OrderByDescending(wp => wp.AddedAt),

                WishlistSortField.ProductName => sortDirection == SortDirection.Asc ?
                    query.OrderBy(wp => wp.Product.Name) :
                    query.OrderByDescending(wp => wp.Product.Name),

                WishlistSortField.SellingPrice => sortDirection == SortDirection.Asc ?
                    query.OrderBy(wp => wp.Product.SellingPrice) :
                    query.OrderByDescending(wp => wp.Product.SellingPrice),

                WishlistSortField.CreatedAt => sortDirection == SortDirection.Asc ?
                    query.OrderBy(wp => wp.Product.CreatedAt) :
                    query.OrderByDescending(wp => wp.Product.CreatedAt),

                WishlistSortField.CategoryName => sortDirection == SortDirection.Asc ?
                    query.OrderBy(wp => wp.Product.Category.Name) :
                    query.OrderByDescending(wp => wp.Product.Category.Name),

                WishlistSortField.AverageRating => sortDirection == SortDirection.Asc ?
                    query.OrderBy(wp => wp.Product.AverageRating) :
                    query.OrderByDescending(wp => wp.Product.AverageRating),

                _ => query.OrderByDescending(wp => wp.AddedAt),
            };

        }

        private async Task ApplyUserOffersAsync(
            IEnumerable<WishlistItemDto> favorites)
        {
            var offers = await _unit.OfferRepository
                .GetDictionariesActiveOffersAsync();

            foreach (var item in favorites)
            {
                int? discount = null;

                if (offers.ProductOffers.TryGetValue(item.ProductDto.ProductId, out var p))
                    discount = p;
                else if (offers.CategoryOffers.TryGetValue(
                    item.ProductDto.CategoryId, out var c))
                    discount = c;
                else
                    discount = offers.GeneralOfferDiscount;

                item.ProductDto.HasActiveOffer = discount.HasValue;
                item.ProductDto.FinalPrice = discount.HasValue
                    ? item.ProductDto.OriginalPrice - (item.ProductDto.OriginalPrice * discount.Value / 100)
                    : item.ProductDto.OriginalPrice;
            }
        }
    }
}
