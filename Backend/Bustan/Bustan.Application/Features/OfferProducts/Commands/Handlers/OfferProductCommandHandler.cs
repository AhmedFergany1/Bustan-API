using Bustan.Application.Common.Bases;
using Bustan.Application.Features.OfferProducts.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.OfferProducts.Commands.Handlers
{
    public class OfferProductCommandHandler : ResponseHandler,
        IRequestHandler<AddProductsToOfferCommand, Response<string>>,
        IRequestHandler<DeleteProductFromOfferCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public OfferProductCommandHandler(
            IUnitOfWorkService unit,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _unit = unit;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(AddProductsToOfferCommand request, CancellationToken cancellationToken)
        {
            await _unit.OfferProductService.AddProductsToOfferAsync(request);

            return Success(request.OfferId, _stringLocalizer[SharedResourceKeys.ProductsAddedToOffer]);
        }

        public async Task<Response<string>> Handle(DeleteProductFromOfferCommand request, CancellationToken cancellationToken)
        {
            await _unit.OfferProductService
                .DeleteProductFromOfferAsync(request);

            return Deleted<string>(_stringLocalizer[SharedResourceKeys.ProductsDeletedfromOffer]);
        }
    }
}
