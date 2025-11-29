using Bustan.Application.Common.Bases;
using Bustan.Application.Features.WishListProducts.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;

namespace Bustan.Application.Features.WishListProducts.Commands.Handlers
{
    public class WishListProductCommandHandler : ResponseHandler,
        IRequestHandler<AddWishListProductCommand, Response<string>>,
        IRequestHandler<DeleteWishListProductCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;

        public WishListProductCommandHandler(IUnitOfWorkService unit)
        {
            _unit = unit;
        }
        public async Task<Response<string>> Handle(AddWishListProductCommand request, CancellationToken cancellationToken)
        {
            var wishListProductId = await _unit.WishListProductService
                .AddWishListProductAsync(request);

            return Success(wishListProductId, "Product added to wishList successfully");
        }

        public async Task<Response<string>> Handle(DeleteWishListProductCommand request, CancellationToken cancellationToken)
        {
           await _unit.WishListProductService
                .DeleteWishListProductAsync(request);

            return Deleted<string>("WishList Product deleted successfully");
        }
    }
}
