

using Bustan.Application.AI.RAG.IServices;
using Bustan.Application.Common.Bases;
using Bustan.Application.Features.RagCollectionFiles.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace Bustan.Application.Features.RagCollectionFiles.Commands.Handlers
{
    public class RagCollectionFileCommandHandler : ResponseHandler,
        IRequestHandler<UploadRagCollectionFileCommand, Response<string>>
    {
        private readonly IRagCollectionFileService _ragFileService;
        private readonly IStringLocalizer<SharedResources> _loc;
        private readonly IRagService _ragService;
        private readonly ILogger<RagCollectionFileCommandHandler> _logger;
        public RagCollectionFileCommandHandler(
            IRagCollectionFileService ragFileService,
            IStringLocalizer<SharedResources> loc,
            IRagService ragService,
            ILogger<RagCollectionFileCommandHandler> logger)
        {
            _ragFileService = ragFileService;
            _loc = loc;
            _ragService = ragService;
            _logger = logger;
        }
        public async Task<Response<string>> Handle(
            UploadRagCollectionFileCommand request, CancellationToken cancellationToken)
        {
            var collectionName = await _ragFileService
                .UploadRagCollectionFileAsync(request);

            try
            {
                using var stream = request.File.OpenReadStream();

                await _ragService.IndexDocumentAsync(
                    stream,
                    request.Name,
                    collectionName
                );

                return Success("",
                    _loc[SharedResourceKeys.IndexedSuccessfully,
                    request.Name, collectionName]);
            }
            catch(Exception ex)
            {
                _logger.LogError($"Error when index {request.Name} at collection {collectionName}. The Exception: {ex.Message}");
                
                return Fail<string>(
                    _loc[SharedResourceKeys.InternalServerError]);
            }
        }

    }
}
