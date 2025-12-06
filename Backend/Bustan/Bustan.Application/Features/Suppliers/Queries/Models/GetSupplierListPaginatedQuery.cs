
using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Suppliers.Enums;
using Bustan.Application.Features.Suppliers.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Suppliers.Queries.Models
{
    public record GetSupplierListPaginatedQuery :
        IRequest<PaginatedResult<SupplierDto>>
    {
        public int PageSize { get; set; } = 10;
        public int PageNumber { get; set; } = 1;
        public SupplierSortField OrderField { get; set; } =
            SupplierSortField.ProductsCount;
        public SortDirection OrderBy { get; set; } =
            SortDirection.Desc;
        public string? SearchTerm { get; set; }

    }
}
