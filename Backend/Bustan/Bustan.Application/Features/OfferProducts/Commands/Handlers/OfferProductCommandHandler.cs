using Bustan.Application.Common.Bases;
using Bustan.Application.Features.OfferProducts.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.OfferProducts.Commands.Handlers
{
    public class OfferProductCommandHandler : ResponseHandler,
        IRequestHandler<AddProductsToOfferCommand, Response<string>>,
        IRequestHandler<DeleteProductFromOfferCommand, Response<string>>
    {
        private readonly IOfferProductService _offerProductService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public OfferProductCommandHandler(
            IOfferProductService offerProductService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _offerProductService = offerProductService;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(AddProductsToOfferCommand request, CancellationToken cancellationToken)
        {
            await _offerProductService.AddProductsToOfferAsync(request);

            return Success(request.OfferId, _stringLocalizer[SharedResourceKeys.ProductsAddedToOffer]);
        }

        public async Task<Response<string>> Handle(DeleteProductFromOfferCommand request, CancellationToken cancellationToken)
        {
            await _offerProductService
                .DeleteProductFromOfferAsync(request);

            return Deleted<string>(_stringLocalizer[SharedResourceKeys.ProductsDeletedfromOffer]);
        }
    }
}
