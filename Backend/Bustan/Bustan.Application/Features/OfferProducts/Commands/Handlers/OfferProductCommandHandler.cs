using Bustan.Application.Common.Bases;
using Bustan.Application.Features.OfferProducts.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;

namespace Bustan.Application.Features.OfferProducts.Commands.Handlers
{
    public class OfferProductCommandHandler : ResponseHandler,
        IRequestHandler<AddProductsToOfferCommand, Response<string>>,
        IRequestHandler<DeleteProductFromOfferCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;

        public OfferProductCommandHandler(IUnitOfWorkService unit)
        {
            _unit = unit;
        }
        public async Task<Response<string>> Handle(AddProductsToOfferCommand request, CancellationToken cancellationToken)
        {
            await _unit.OfferProductService.AddProductsToOfferAsync(request);

            return Success("Products added successfully");
        }

        public async Task<Response<string>> Handle(DeleteProductFromOfferCommand request, CancellationToken cancellationToken)
        {
            await _unit.OfferProductService
                .DeleteProductFromOfferAsync(request);

            return Deleted<string>("Product Deleted From Offer Successfully");
        }
    }
}
