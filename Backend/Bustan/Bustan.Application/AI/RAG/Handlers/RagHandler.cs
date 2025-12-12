using Bustan.Application.AI.RAG.IServices;
using Bustan.Application.AI.RAG.Models;
using Bustan.Application.Common.Bases;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.AI.RAG.Handlers
{
    public class RagHandler : ResponseHandler,
        IRequestHandler<UploadAndIndexFileQuery, Response<string>>,
        IRequestHandler<AskRag, Response<string>>
    {
        private readonly IRagService _ragService;
        IStringLocalizer<SharedResources> _localizer;
        public RagHandler(
            IRagService ragService,
            IStringLocalizer<SharedResources> localizer)
        {
            _ragService = ragService;
            _localizer = localizer;
        }
        public async Task<Response<string>> Handle(
            UploadAndIndexFileQuery request, CancellationToken cancellationToken)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest<string>(
                    _localizer[SharedResourceKeys.Required, SharedResourceKeys.File]);

            if (string.IsNullOrWhiteSpace(request.CollectionName))
                return BadRequest<string>(
                    _localizer[SharedResourceKeys.CollectionNameRequired]);

            try
            {
                using var stream = request.File.OpenReadStream();
                
                await _ragService.IndexDocumentAsync(
                    stream,
                    request.File.FileName,
                    request.CollectionName
                );

                return Success("", 
                    _localizer[SharedResourceKeys.IndexedSuccessfully,
                    request.File.FileName, request.CollectionName]);
            }
            catch
            {
                return Fail<string>(
                    _localizer[SharedResourceKeys.InternalServerError]);
            }
        }

        public async Task<Response<string>> Handle(
            AskRag request, CancellationToken cancellationToken)
        {
            var result = await _ragService
                .AskWithRAGAsync(
                    request.Question,
                    request.CollectionName
                );

            return Success(result);
        }
    }
}
