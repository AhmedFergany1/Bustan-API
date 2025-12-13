using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Products.Enums;
using Bustan.Application.Features.RagCollecton.Enums;
using Bustan.Application.Features.RagCollecton.Queries.Results;
using MediatR;


namespace Bustan.Application.Features.RagCollecton.Queries.Models
{
    public record GetRagCollectionPaginatedQuery
        : IRequest<PaginatedResult<RagCollectionDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;

        public RagCollectionSortField SortField { get; init; }
            = RagCollectionSortField.CreatedAt;

        public SortDirection SortDirection { get; init; }
            = SortDirection.Desc;

        public DateTime? FromDate { get; init; }
        public DateTime? ToDate { get; init; }

        public string? SearchTerm { get; init; }
    }
}