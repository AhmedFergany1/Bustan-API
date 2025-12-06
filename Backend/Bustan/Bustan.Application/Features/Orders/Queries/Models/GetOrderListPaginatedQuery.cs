using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Orders.Enums;
using Bustan.Application.Features.Orders.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Orders.Queries.Models
{
    public record GetOrderListPaginatedQuery
        : IRequest<PaginatedResult<OrderDto>>
    {
        public int PageSize { get; set; } = 10;
        public int PageNumber { get; set; } = 1;
        public OrderSortField OrderField { get; set; } = 
            OrderSortField.CreatedAt;
        public SortDirection OrderBy { get; set; } =
            SortDirection.Desc;
    }
}
