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
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public OfferSortField OrderField { get; set; } = 
            OfferSortField.Active;
        public SortDirection OrderBy { get; set; } = 
            SortDirection.Desc;
        public string? SearchTerm { get; set; }
        [JsonIgnore]
        public bool? IsActive { get; set; } = null;
    }
}
