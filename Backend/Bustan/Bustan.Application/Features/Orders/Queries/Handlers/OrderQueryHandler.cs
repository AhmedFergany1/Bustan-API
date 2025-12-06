using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Orders.Commands.Results;
using Bustan.Application.Features.Orders.Queries.Models;
using Bustan.Application.Features.Orders.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Orders.Queries.Handlers
{
    public class OrderQueryHandler : ResponseHandler,
        IRequestHandler<GetMyOrderByIdQuery, Response<OrderDetailsDto>>,
        IRequestHandler<GetOrderListPaginatedQuery, PaginatedResult<OrderDto>>,
        IRequestHandler<GetOrderByIdForAdminQuery, Response<OrderDetailsDto>>

    {
        private readonly IOrderService _orderService;
        private readonly IStringLocalizer<SharedResources> _localizer;
        private readonly ICurrentUserService _currentUserService;
        public OrderQueryHandler(
            IOrderService orderService,
            IStringLocalizer<SharedResources> localizer,
            ICurrentUserService currentUserService)
        {
            _orderService = orderService;
            _localizer = localizer;
            _currentUserService = currentUserService;
        }
        public async Task<Response<OrderDetailsDto>> Handle(
            GetMyOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            var order = await _orderService
                .GetOrderByIdAsync(request.OrderId, userId);

            return Success(order, _localizer[SharedResourceKeys.DataRetrievedSuccessfully]);
        }

        public async Task<Response<OrderDetailsDto>> Handle(
            GetOrderByIdForAdminQuery request, CancellationToken cancellationToken)
        {
            var order = await _orderService
                .GetOrderByIdAsync(request.OrderId);

            return Success(order, _localizer[SharedResourceKeys.DataRetrievedSuccessfully]);
        }

        public async Task<PaginatedResult<OrderDto>> Handle(
            GetOrderListPaginatedQuery request, CancellationToken cancellationToken)
        {
            var paginated = await _orderService
                .GetOrderPaginatedResultAsync(request);

            return paginated;
        }
    }
}
