using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.RagCollecton.Queries.Models;
using Bustan.Application.Features.RagCollecton.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.RagCollecton.Queries.Handlers
{
    public class RagCollectionQueryHandler : ResponseHandler,
        IRequestHandler<GetRagCollectionPaginatedQuery, PaginatedResult<RagCollectionDto>>,
        IRequestHandler<GetRagCollectionDetailsQuery, Response<RagCollectionDetailsDto>>
    {
        private readonly IRagCollectionService _ragCollectionService;
        private readonly IStringLocalizer<SharedResources> _loc;
        public RagCollectionQueryHandler(
            IRagCollectionService ragCollectionService,
            IStringLocalizer<SharedResources> loc)
        {
            _ragCollectionService = ragCollectionService;
            _loc = loc;
        }
        public Task<PaginatedResult<RagCollectionDto>> Handle(
            GetRagCollectionPaginatedQuery request, CancellationToken cancellationToken)
        {
            var paginated = _ragCollectionService
                .GetRagCollectionPaginatedAsync(request);

            return paginated;
        }

        public async Task<Response<RagCollectionDetailsDto>> Handle(
            GetRagCollectionDetailsQuery request, CancellationToken cancellationToken)
        {
            var collection = await _ragCollectionService
                .GetRagCollectionDetailsAsync(request.RagId);

            return Success(collection, 
                _loc[SharedResourceKeys.DataRetrievedSuccessfully]);
        }
    }
}
