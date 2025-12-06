using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Enums;
using Bustan.Application.Features.WishLists.Enums;
using Bustan.Application.Features.WishLists.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.WishLists.Queries.Models
{
    public record GetWishListProductsPaginatedQuery
        :IRequest<Response<WishListProductsDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public WishlistSortField SortField { get; init; }
            = WishlistSortField.AddedAt;
        public SortDirection SortDirection { get; init; }
            = SortDirection.Desc;

        public string? CategoryId { get; init; }
        public string? SearchTerm { get; set; }
    }
}






