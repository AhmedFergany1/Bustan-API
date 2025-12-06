using Bustan.Application.Common.Bases;
using Bustan.Application.Features.WishListProducts.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.WishListProducts.Commands.Handlers
{
    public class WishListProductCommandHandler : ResponseHandler,
        IRequestHandler<AddWishListProductCommand, Response<string>>,
        IRequestHandler<DeleteWishListProductCommand, Response<string>>
    {
        private readonly IWishListProductService _wishListProduct;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public WishListProductCommandHandler(
            IWishListProductService wishListProduct,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _wishListProduct = wishListProduct;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(AddWishListProductCommand request, CancellationToken cancellationToken)
        {
            var wishListProductId = await _wishListProduct
                .AddWishListProductAsync(request.ProductId);

            return Success(wishListProductId,
                _stringLocalizer[SharedResourceKeys.ProductAddedToWishList]);
        }

        public async Task<Response<string>> Handle(DeleteWishListProductCommand request, CancellationToken cancellationToken)
        {
           await _wishListProduct
                .DeleteWishListProductAsync(request.ProductId);

            return Deleted<string>(
                _stringLocalizer[SharedResourceKeys.ProductDeletedFromWishList]);
        }
    }
}
