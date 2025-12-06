

using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Categories.Enums;
using Bustan.Application.Features.Categories.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Categories.Queries.Models
{
    public record GetCategoryListPaginatedQuery 
        : IRequest<PaginatedResult<CategoryDto>>
    {
        public int PageSize { get; set; } = 10;
        public int PageNumber { get; set; } = 1;
        public CategorySortField OrderField { get; set; } = 
            CategorySortField.ProductCount;
        public SortDirection OrderBy { get; set; } = 
            SortDirection.Desc;
        public string? SearchTerm { get; set; }
    }
}
