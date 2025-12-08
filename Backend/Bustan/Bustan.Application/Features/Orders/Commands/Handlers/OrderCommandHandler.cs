using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Orders.Commands.Models;
using Bustan.Application.Features.Orders.Commands.Results;
using Bustan.Application.Features.Orders.Events.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Orders.Commands.Handlers
{
    public class OrderCommandHandler : ResponseHandler,
        IRequestHandler<AddOrderCommand, Response<OrderDetailsDto>>,
        IRequestHandler<UpdateOrderStatusCommand, Response<string>>,
        IRequestHandler<UploadInvoicePdfCommand, Response<string>>,
        IRequestHandler<SoftDeleteOrderCommand, Response<string>>,
        IRequestHandler<DeleteOrderCommand, Response<string>>
    {
        private readonly IOrderService _orderService;
        private readonly IStringLocalizer<SharedResources> _localizer;
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUserService;
        public OrderCommandHandler(
            IOrderService orderService,
            IStringLocalizer<SharedResources> localizer,
            IMediator mediator,
            ICurrentUserService currentUserService)
        {
            _orderService = orderService;
            _localizer = localizer;
            _mediator = mediator;
            _currentUserService = currentUserService;
        }
        public async Task<Response<OrderDetailsDto>> Handle(
            AddOrderCommand request, CancellationToken cancellationToken)
        {
            var orderDto = await _orderService
                .AddOrderAsync(request);

            return Success(orderDto, 
                _localizer[SharedResourceKeys.OrderAdded]);
        }

        public async Task<Response<string>> Handle(
            UpdateOrderStatusCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderService
                .UpdateOrderStatusAsync(request);

            await _mediator.Publish(new OrderStatusChangedEvent(
                order.Id,
                order.AppUser.Email!,
                order.Status,
                _currentUserService.UserLanguage
            ), cancellationToken);

            return Success(order.Id, 
                _localizer[SharedResourceKeys.OrderStatusUpdated]);
        }

        public async Task<Response<string>> Handle(
            UploadInvoicePdfCommand request, CancellationToken cancellationToken)
        {
            await _orderService
                .UploadInvoicePdfAsync(request);

            return Success(request.OrderId, 
                _localizer[SharedResourceKeys.InvoicePdfUploaded]);
        }

        public async Task<Response<string>> Handle(
            SoftDeleteOrderCommand request, CancellationToken cancellationToken)
        {
            await _orderService.SoftDeleteOrderAsync(request.OrderId);

            return Deleted<string>(_localizer
                [SharedResourceKeys.DataDeletedSuccessfully]);
        }

        public async Task<Response<string>> Handle(
            DeleteOrderCommand request, CancellationToken cancellationToken)
        {
            await _orderService.DeleteOrderAsync(request.OrderId);

            return Deleted<string>(_localizer
                [SharedResourceKeys.DataDeletedSuccessfully]);
        }
    }
}
