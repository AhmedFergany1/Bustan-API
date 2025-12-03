

using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Categories.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Categories.Queries.Models
{
    public record GetCategoryListPaginatedQuery 
        : IRequest<PaginatedResult<CategoryDto>>
    {
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public string OrderField { get; set; } = "productcount";
        public string OrderBy { get; set; } = "desc";
        public string? SearchTerm { get; set; }
    }
}
