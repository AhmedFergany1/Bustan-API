using Bustan.Application.Common.Bases;
using Bustan.Application.Features.WishListProducts.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.WishListProducts.Commands.Handlers
{
    public class WishListProductCommandHandler : ResponseHandler,
        IRequestHandler<AddWishListProductCommand, Response<string>>,
        IRequestHandler<DeleteWishListProductCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public WishListProductCommandHandler(
            IUnitOfWorkService unit,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _unit = unit;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(AddWishListProductCommand request, CancellationToken cancellationToken)
        {
            var wishListProductId = await _unit.WishListProductService
                .AddWishListProductAsync(request);

            return Success(wishListProductId, _stringLocalizer[SharedResourceKeys.ProductAddedToWishList]);
        }

        public async Task<Response<string>> Handle(DeleteWishListProductCommand request, CancellationToken cancellationToken)
        {
           await _unit.WishListProductService
                .DeleteWishListProductAsync(request);

            return Deleted<string>(_stringLocalizer[SharedResourceKeys.ProductDeletedFromWishList]);
        }
    }
}
