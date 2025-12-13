using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.RagCollectionFiles.Enums;
using Bustan.Application.Features.RagCollectionFiles.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.RagCollectionFiles.Queries.Models
{
    public class GetRagCollectionFilesPaginatedQuery
        : IRequest<PaginatedResult<RagCollectionFileDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;

        public RagCollectionFileSortField SortField { get; init; }
            = RagCollectionFileSortField.CreatedAt;

        public SortDirection SortDirection { get; init; }
            = SortDirection.Desc;

        public string? CollectionId { get; init; }

        public DateTime? FromDate { get; init; }
        public DateTime? ToDate { get; init; }

        public string? SearchTerm { get; init; }
    }
}
