using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Products.Enums;
using Bustan.Application.Features.Products.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Products.Queries.Models
{
    public record GetAdminProductPaginatedQuery
        : IRequest<PaginatedResult<AdminProductListDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;

        public AdminProductSortField SortField { get; init; }
            = AdminProductSortField.CreatedAt;

        public SortDirection SortDirection { get; init; }
            = SortDirection.Desc;

        public DateTime? FromDate { get; init; }
        public DateTime? ToDate { get; init; }

        public string? SearchTerm { get; init; }
        public bool? InStockOnly { get; init; }
        public bool? HasActiveOffer { get; init; }
        public string? CategoryId { get; init; }
    }
}
