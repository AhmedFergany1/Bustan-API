using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Enums;
using Bustan.Application.Features.Carts.Enums;
using Bustan.Application.Features.Carts.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Carts.Queries.Models
{
    public record GetCartItemsPaginatedByUserId 
        : IRequest<Response<CartDto>>
    {
        public int PageSize { get; set; } = 10;
        public int PageNumber { get; set; } = 1;
        public CartSortField OrderField { get; set; } = CartSortField.Subtotal;
        public SortDirection OrderBy { get; set; } = SortDirection.Desc;
        public string? SearchTerm { get; set; }
    }
}
