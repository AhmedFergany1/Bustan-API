using Bustan.Application.Common.Bases;
using Bustan.Application.Features.WishListProducts.Queries.Models;
using Bustan.Application.Interfaces.IServices;
using MediatR;

namespace Bustan.Application.Features.WishListProducts.Queries.Handlers
{
    public class WishListProductQueryHandler : ResponseHandler,
        IRequestHandler<CheckProductInWishlistQuery, Response<bool>>
    {
        private readonly IWishListProductService _wishListProductService;

        public WishListProductQueryHandler(IWishListProductService wishListProductService)
        {
            _wishListProductService = wishListProductService;
        }
        public async Task<Response<bool>> Handle(
            CheckProductInWishlistQuery request, CancellationToken cancellationToken)
        {
            var ifExist = await _wishListProductService
                .CheckProductInWishlist(request.ProductId);

            return Success(ifExist);
        }
    }
}
