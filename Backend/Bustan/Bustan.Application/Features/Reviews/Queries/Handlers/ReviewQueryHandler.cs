using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Reviews.Queries.Models;
using Bustan.Application.Features.Reviews.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Reviews.Queries.Handlers
{
    public class ReviewQueryHandler : ResponseHandler,
        IRequestHandler<GetAdminReviewsPaginatedQuery, 
            PaginatedResult<ReviewAdminListDto>>,
        IRequestHandler<GetAdminReviewDetailsQuery, Response<ReviewAdminDetailsDto>>
    {
        private readonly IReviewService _reviewService;
        private readonly IStringLocalizer<SharedResources> _localizer;
        public ReviewQueryHandler(
            IReviewService reviewService,
            IStringLocalizer<SharedResources> localizer)
        {
            _reviewService = reviewService;
            _localizer = localizer;
        }
        public Task<PaginatedResult<ReviewAdminListDto>> Handle(
            GetAdminReviewsPaginatedQuery request, CancellationToken cancellationToken)
        {
            var paginated = _reviewService
                .GetReviewsPaginatedResultAsync(request);

            return paginated;
        }

        public async Task<Response<ReviewAdminDetailsDto>> Handle(
            GetAdminReviewDetailsQuery request, CancellationToken cancellationToken)
        {
            var dto = await _reviewService
                .GetReviewAdminDetailsByIdAsync(request.ReviewId);

            return Success(dto, _localizer[SharedResourceKeys.DataRetrievedSuccessfully]);
        }
    }
}
