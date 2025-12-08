using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Offers.Enums;
using Bustan.Application.Features.Offers.Queries.Results;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.Offers.Queries.Models
{
    public record GetOfferListPaginatedQuery
        : IRequest<PaginatedResult<OfferDto>>
    {
        public int PageSize { get; init; } = 10;
        public int PageNumber { get; init; } = 1;
        public OfferSortField OrderField { get; init; } = 
            OfferSortField.Active;
        public SortDirection OrderBy { get; init; } = 
            SortDirection.Desc;
        public string? SearchTerm { get; init; }
        public OfferStatus Status { get; init; } = 
            OfferStatus.Active;
        public DateTime? FromDate { get; init; } 
        public DateTime? ToDate { get; init; }
    }
}
