using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Offers.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Offers.Commands.Handlers
{
    public class OfferCommandHandler : ResponseHandler,
        IRequestHandler<AddOfferCommand, Response<string>>,
        IRequestHandler<UpdateOfferCommand, Response<string>>,
        IRequestHandler<DeleteOfferCommand, Response<string>>,
        IRequestHandler<SoftDeleteOfferCommand, Response<string>>,
        IRequestHandler<ExtendOfferEndDateCommand, Response<string>>
    {
        private readonly IOfferService _offerService;
        private readonly IStringLocalizer<SharedResources> _sharedResources; 

        public OfferCommandHandler(
            IOfferService offerService,
            IStringLocalizer<SharedResources> sharedResources)
        {
            _offerService = offerService;
            _sharedResources = sharedResources;
        }
        public async Task<Response<string>> Handle(
            AddOfferCommand request, CancellationToken cancellationToken)
        {
            var offerId = await _offerService.AddOfferAsync(request);

            return Success(offerId, 
                _sharedResources[SharedResourceKeys.OfferAdded]);
        }

        public async Task<Response<string>> Handle(
            UpdateOfferCommand request, CancellationToken cancellationToken)
        {
            var offerId = await _offerService.UpdateOfferAsync(request);

            return Success(offerId, 
                _sharedResources[SharedResourceKeys.OfferUpdated]);
        }

        public async Task<Response<string>> Handle(
            DeleteOfferCommand request, CancellationToken cancellationToken)
        {
            await _offerService.DeleteOfferAsync(request.Id);

            return Deleted<string>(
                _sharedResources[SharedResourceKeys.OfferDeleted]);
        }

        public async Task<Response<string>> Handle(
            ExtendOfferEndDateCommand request, CancellationToken cancellationToken)
        {
            await _offerService.ExtendOfferEndDate(request);

            return Success(request.Id, 
                _sharedResources[SharedResourceKeys.OfferExpireUpdated]);
        }

        public async Task<Response<string>> Handle(
            SoftDeleteOfferCommand request, CancellationToken cancellationToken)
        {
            await _offerService.SoftDeleteOfferAsync(request.Id);

            return Deleted<string>(_sharedResources
                [SharedResourceKeys.OfferDeleted]);
        }
    }
}
