using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Features.WishListProducts.Queries.Results;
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
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public WishListService(IUnitOfWorkRepository unit, IMapper mapper, IProductService productService)
        {
            _unit = unit;
            _mapper = mapper;
            _productService = productService;
        }
        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.WishlistProductRepository
                .IsExistByIdAsync(id);
        }
        public async Task<WishListProductsDto> GetWishListWithPaginatedItems(GetWishListProductsPaginatedByUserIdQuery request)
        {
            var wishList = await _unit.WishlistRepository
                .FindAsync(w => w.AppUserId == request.AppUserId) ??
                throw new NotFoundException("WishList of User", request.AppUserId);

            IQueryable<WishlistProduct> querableWishListProduct = string.IsNullOrWhiteSpace(request.SearchTerm) ?
             _unit.WishlistProductRepository
                .FindAllAsQuarable(wp => wp.WishlistId == wishList.Id)
             :
             _unit.WishlistProductRepository
                .FindAllAsQuarable(wp =>
                    wp.WishlistId == wishList.Id &&
                    (
                        wp.Product.Name.Contains(request.SearchTerm.Trim()) ||
                        wp.Product.Category.Name.Contains(request.SearchTerm.Trim())
                    )
                );

            querableWishListProduct = (request.OrderField.Trim().ToLower(), request.OrderBy.Trim().ToLower())
                switch
            {
                ("addedat", "asc") => querableWishListProduct.OrderBy(wp => wp.AddedAt),
                ("addedat", "desc") => querableWishListProduct.OrderByDescending(wp => wp.AddedAt),
                ("name", "asc") => querableWishListProduct.OrderBy(wp => wp.Product.Name),
                ("name", "desc") => querableWishListProduct.OrderByDescending(wp => wp.Product.Name),
                ("price", "asc") => querableWishListProduct.OrderBy(wp => wp.Product.SellingPrice),
                ("price", "desc") => querableWishListProduct.OrderByDescending(wp => wp.Product.SellingPrice),
                ("createdat", "asc") => querableWishListProduct.OrderBy(wp => wp.Product.CreatedAt),
                ("createdat", "desc") => querableWishListProduct.OrderByDescending(wp => wp.Product.CreatedAt),
                ("category", "asc") => querableWishListProduct.OrderBy(wp => wp.Product.Category.Name),
                ("category", "desc") => querableWishListProduct.OrderByDescending(wp => wp.Product.Category.Name),
                ("rating", "asc") => querableWishListProduct.OrderBy(wp => wp.Product.Reviews.Any() ? wp.Product.Reviews.Average(r => r.Rating) : null),
                ("rating", "desc") => querableWishListProduct.OrderByDescending(wp => wp.Product.Reviews.Any() ? wp.Product.Reviews.Average(r => r.Rating) : null),
                _ => querableWishListProduct.OrderByDescending(wp => wp.AddedAt),
            };

            var paginated = await querableWishListProduct
                  .ProjectTo<WishlistItemDto>(_mapper.ConfigurationProvider)
                  .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            foreach (var item in paginated.Data)
            {
                var offer = await _productService
                    .GetMaxOfferAsync(item.ProductDto.Id, item.ProductDto.Category.Id);

                _productService.MapOfferWithProductDto(offer, item.ProductDto);
            }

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
                AppUserId = request.AppUserId,
                Items = cleanPaginated
            };

            return wishListProductsDto;
        }

        public async Task ClearWishListByUserId(string userId)
        {
            var wishList = await _unit.WishlistRepository
                .FindAsync(w => w.AppUserId == userId, ["WishlistProducts"]) ??
                throw new NotFoundException("WishList of User", userId);

            foreach (var wish in wishList.WishlistProducts.ToList())
                _unit.WishlistProductRepository.Delete(wish);
            
            wishList.WishlistProducts.Clear();
            _unit.WishlistRepository.Update(wishList);

            await _unit.CompleteAsync();
        }
    }
}
