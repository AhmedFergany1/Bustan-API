using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Offers.Queries.Results;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.Offers.Queries.Models
{
    public record GetOfferListPaginatedQuery : IRequest<PaginatedResult<OfferDto>>
    {
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public string OrderField { get; set; } = "active";
        public string OrderBy { get; set; } = "desc";
        public string? SearchTerm { get; set; }
        [JsonIgnore]
        public bool? IsActive { get; set; } = null;
    }
}
