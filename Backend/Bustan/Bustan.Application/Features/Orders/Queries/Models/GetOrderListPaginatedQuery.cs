using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Orders.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Orders.Queries.Models
{
    public record GetOrderListPaginatedQuery: IRequest<PaginatedResult<OrderDto>>
    {
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public string OrderField { get; set; } = "createdat";
        public string OrderBy { get; set; } = "desc";
    }
}
