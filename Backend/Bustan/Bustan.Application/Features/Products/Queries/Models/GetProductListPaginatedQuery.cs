using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Products.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Products.Queries.Models
{
    public record GetProductListPaginatedQuery : IRequest<PaginatedResult<ProductDto>>
    {
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public string OrderField { get; set; } = "createdat";
        public string OrderBy { get; set; } = "desc";
        public string? SearchTerm { get; set; }
    }
}
