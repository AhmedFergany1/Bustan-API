

using Bustan.Application.Common.Bases;
using Bustan.Application.Features.RagCollecton.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.RagCollecton.Commands.Handlers
{
    public class RagCollectionCommandHandler : ResponseHandler,
        IRequestHandler<AddRagCollectionCommand, Response<string>>,
        IRequestHandler<DeleteRagCollectionCommand, Response<string>>,
        IRequestHandler<UpdatePrimeRagCollectionCommand, Response<string>>
    {
        private readonly IRagCollectionService _ragCollectionService;
        private readonly IStringLocalizer<SharedResources> _loc;
        public RagCollectionCommandHandler(
            IRagCollectionService ragCollectionService,
            IStringLocalizer<SharedResources> loc)
        {
            _ragCollectionService = ragCollectionService;
            _loc = loc;
        }
        public async Task<Response<string>> Handle(
            AddRagCollectionCommand request, CancellationToken cancellationToken)
        {
            var collectionId = await _ragCollectionService
                .AddRagCollectionAsync(request);

            return Created(collectionId, 
                _loc[SharedResourceKeys.DataCreatedSuccessfully]);
        }

        public async Task<Response<string>> Handle(
            DeleteRagCollectionCommand request, CancellationToken cancellationToken)
        {
            await _ragCollectionService
                .DeleteRagCollectionAsync(request.RagCollectonId);

            return Deleted<string>(_loc
                [SharedResourceKeys.DataDeletedSuccessfully]);
        }

        public async Task<Response<string>> Handle(
            UpdatePrimeRagCollectionCommand request, CancellationToken cancellationToken)
        {
            await _ragCollectionService
                .UpdatePrimeRagCollectionAsync(request.RagId);

            return Success<string>(_loc
                [SharedResourceKeys.DataUpdatedSuccessfully]);
        }
    }
}
