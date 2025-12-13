using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Products.Queries.Results;
using Bustan.Application.Features.WishListProducts.Queries.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.WishListProducts.Queries.Handlers
{
    public class WishListProductQueryHandler : ResponseHandler,
        IRequestHandler<CheckProductInWishlistQuery, Response<bool>>,
        IRequestHandler<GetProductDetailsWishQuery, Response<UserProductDetailsDto>>
    {
        private readonly IWishListProductService _wishListProductService;
        private readonly IStringLocalizer<SharedResources> _loc;

        public WishListProductQueryHandler(
            IWishListProductService wishListProductService,
            IStringLocalizer<SharedResources> loc)
        {
            _wishListProductService = wishListProductService;
            _loc = loc;
        }
        public async Task<Response<bool>> Handle(
            CheckProductInWishlistQuery request, CancellationToken cancellationToken)
        {
            var ifExist = await _wishListProductService
                .CheckProductInWishlist(request.ProductId);

            return Success(ifExist);
        }

        public async Task<Response<UserProductDetailsDto>> Handle(
            GetProductDetailsWishQuery request, CancellationToken cancellationToken)
        {
            var itemDetails = await _wishListProductService
                .GetProductDetailsInWishAsync(request.WishId);

            return Success(itemDetails, 
                _loc[SharedResourceKeys.DataRetrievedSuccessfully]);
        }
    }
}
