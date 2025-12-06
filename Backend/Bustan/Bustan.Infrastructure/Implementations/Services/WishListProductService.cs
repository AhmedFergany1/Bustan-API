using AutoMapper;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Features.WishListProducts.Commands.Models;
using Bustan.Application.Features.WishListProducts.Queries.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class WishListProductService : IWishListProductService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public WishListProductService(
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

        public async Task<string> AddWishListProductAsync(string productId)
        {
            var userId = _currentUserService.UserId;

            var wishList = await _unit.WishlistRepository
                .FindAsync(w => w.AppUserId == userId) ??
                throw new NotFoundException("WishlistOfUser", userId);

            var wishListProduct = new WishlistProduct
            {
                ProductId = productId,
                WishlistId = wishList.Id
            };

            await _unit.WishlistProductRepository.AddAsync(wishListProduct);
            await _unit.CompleteAsync();

            return wishListProduct.Id;
        }
        public async Task DeleteWishListProductAsync(string productId)
        {
            var userId = _currentUserService.UserId;

            var wishList = await _unit.WishlistRepository
               .FindAsync(w => w.AppUserId == userId) ??
               throw new NotFoundException("WishlistOfUser", userId);

            var wishListProduct = await _unit.WishlistProductRepository
                .FindAsync(wp =>
                wp.WishlistId == wishList.Id &&
                wp.ProductId == productId) ??
                throw new NotFoundException("WishlistProduct", productId);

            _unit.WishlistProductRepository.Delete(wishListProduct);
            await _unit.CompleteAsync();
        }

        public async Task<bool> CheckProductInWishlist(string productId)
        {
            var userId = _currentUserService.UserId;

            var wishList = await _unit.WishlistRepository
                .FindAsync(w => w.AppUserId == userId) ??
               throw new NotFoundException("WishlistOfUser", userId);

            var wishListProduct = await _unit.WishlistProductRepository
                .FindAsync(wp =>
                    wp.WishlistId == wishList.Id &&
                    wp.ProductId == productId
                );

            return wishListProduct != null;
        }
    }
}
