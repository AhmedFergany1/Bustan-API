using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Reviews.Enums;
using Bustan.Application.Features.Reviews.Queries.Results;
using Bustan.Domain.Enums;
using MediatR;

namespace Bustan.Application.Features.Reviews.Queries.Models
{
    public class GetAdminReviewsPaginatedQuery 
        : IRequest<PaginatedResult<ReviewAdminListDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;

        public ReviewSortField SortField { get; init; }
            = ReviewSortField.CreatedAt;

        public SortDirection SortDirection { get; init; }
            = SortDirection.Desc;

        public ReviewStatus? Status { get; init; } = null; // null = All

        public string? ProductId { get; init; }
        public string? UserId { get; init; }

        public DateTime? FromDate { get; init; }
        public DateTime? ToDate { get; init; }
    }
}
