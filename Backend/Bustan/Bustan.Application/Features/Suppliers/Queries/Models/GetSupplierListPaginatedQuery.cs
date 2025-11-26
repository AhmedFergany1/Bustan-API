
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Suppliers.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Suppliers.Queries.Models
{
    public record GetSupplierListPaginatedQuery :
        IRequest<PaginatedResult<SupplierDto>>
    {
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public string OrderField { get; set; } = "name";
        public string OrderBy { get; set; } = "asc";
        public string? SearchTerm { get; set; }

    }
}
