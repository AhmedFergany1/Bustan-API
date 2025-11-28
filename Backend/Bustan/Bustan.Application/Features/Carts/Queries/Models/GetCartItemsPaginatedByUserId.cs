using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Carts.Queries.Results;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.Carts.Queries.Models
{
    public record GetCartItemsPaginatedByUserId : IRequest<Response<CartDto>>
    {
        [JsonIgnore]
        public string UserId { get; set; } = string.Empty;
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public string OrderField { get; set; } = "subtotal";
        public string OrderBy { get; set; } = "desc";
        public string? SearchTerm { get; set; }
    }
}
