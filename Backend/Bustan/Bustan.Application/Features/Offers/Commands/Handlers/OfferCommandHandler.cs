using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Offers.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;

namespace Bustan.Application.Features.Offers.Commands.Handlers
{
    public class OfferCommandHandler : ResponseHandler,
        IRequestHandler<AddOfferCommand, Response<string>>,
        IRequestHandler<UpdateOfferCommand, Response<string>>,
        IRequestHandler<DeleteOfferCommand, Response<string>>,
        IRequestHandler<ExtendOfferEndDateCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;

        public OfferCommandHandler(IUnitOfWorkService unit)
        {
            _unit = unit;
        }
        public async Task<Response<string>> Handle(AddOfferCommand request, CancellationToken cancellationToken)
        {
            var offerId = await _unit.OfferService.AddOfferAsync(request);

            return Success(offerId, "Offer Added Successfully");
        }

        public async Task<Response<string>> Handle(UpdateOfferCommand request, CancellationToken cancellationToken)
        {
            var offerId = await _unit.OfferService.UpdateOfferAsync(request);

            return Success(offerId, "Offer Updated Successfully");
        }

        public async Task<Response<string>> Handle(DeleteOfferCommand request, CancellationToken cancellationToken)
        {
            await _unit.OfferService.DeleteOfferAsync(request.Id);

            return Deleted<string>("Offer Deleted Successfully");
        }

        public async Task<Response<string>> Handle(ExtendOfferEndDateCommand request, CancellationToken cancellationToken)
        {
            await _unit.OfferService.ExtendOfferEndDate(request);

            return Success("Offer EndDate Updated Successfully");
        }
    }
}
