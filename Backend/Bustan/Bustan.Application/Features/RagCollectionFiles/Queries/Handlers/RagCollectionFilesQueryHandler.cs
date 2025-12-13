using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.RagCollectionFiles.Queries.Models;
using Bustan.Application.Features.RagCollectionFiles.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.RagCollectionFiles.Queries.Handlers
{
    public class RagCollectionFilesQueryHandler : ResponseHandler,
        IRequestHandler<GetRagCollectionFilesPaginatedQuery, PaginatedResult<RagCollectionFileDto>>,
        IRequestHandler<GetRagCollectionFileDetailsQuery, Response<RagCollectionFileDetailsDto>>,
        IRequestHandler<OpenRagCollectionFileQuery, string>
    {
        private readonly IRagCollectionFileService _ragCollectionFileService;
        private readonly IStringLocalizer<SharedResources> _loc;
        public RagCollectionFilesQueryHandler(
            IRagCollectionFileService ragCollectionFileService,
            IStringLocalizer<SharedResources> loc)
        {
            _ragCollectionFileService = ragCollectionFileService;
            _loc = loc;
        }
        public async Task<PaginatedResult<RagCollectionFileDto>> Handle(
            GetRagCollectionFilesPaginatedQuery request, CancellationToken cancellationToken)
        {
            var paginated = await _ragCollectionFileService
                .GetRagCollectionFilesPaginatedAsync(request);

            return paginated;
        }

        public async Task<Response<RagCollectionFileDetailsDto>> Handle(
            GetRagCollectionFileDetailsQuery request, CancellationToken cancellationToken)
        {
            var fileDetailse = await _ragCollectionFileService
                .GetRagCollectionFileDetailsAsync(request.FileId);

            return Success(fileDetailse, 
                _loc[SharedResourceKeys.DataRetrievedSuccessfully]);
        }

        public async Task<string> Handle(
            OpenRagCollectionFileQuery request, CancellationToken cancellationToken)
        {
            var fileUrl = await _ragCollectionFileService
                .GetFilePathAsync(request.FileId);

            return fileUrl;
        }
    }
}
