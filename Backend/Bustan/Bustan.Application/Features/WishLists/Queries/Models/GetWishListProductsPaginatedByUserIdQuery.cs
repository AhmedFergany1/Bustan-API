using Bustan.Application.Common.Bases;
using Bustan.Application.Features.WishLists.Queries.Results;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.WishLists.Queries.Models
{
    public record GetWishListProductsPaginatedByUserIdQuery
        :IRequest<Response<WishListProductsDto>>
    {
        [JsonIgnore]
        public string AppUserId { get; set; } = string.Empty;
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public string OrderField { get; set; } = "addedat";
        public string OrderBy { get; set; } = "desc";
        public string? SearchTerm { get; set; }
    }
}
