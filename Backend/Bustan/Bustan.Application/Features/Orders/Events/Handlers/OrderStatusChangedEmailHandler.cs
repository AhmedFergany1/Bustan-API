using Bustan.Application.Background;
using Bustan.Application.Features.Orders.Events.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Orders.Events.Handlers
{
    public class OrderStatusChangedEmailHandler :
        INotificationHandler<OrderStatusChangedEvent>
    {
        private readonly IEmailService _emailService;
        private readonly IStringLocalizer<SharedResources> _localizer;
        private readonly IBackgroundTaskQueue _taskQueue;

        public OrderStatusChangedEmailHandler(
            IEmailService emailService,
            IStringLocalizer<SharedResources> localizer,
            IBackgroundTaskQueue taskQueue)
        {
            _emailService = emailService;
            _localizer = localizer;
            _taskQueue = taskQueue;
        }
        public Task Handle(OrderStatusChangedEvent notification, CancellationToken cancellationToken)
        {
            _taskQueue.QueueBackgroundWorkItem(async token =>
            {
                string subject = 
                    _localizer[SharedResourceKeys.OrderStatusChangedSubject,
                        notification.OrderId
                    ];
                
                string body = 
                    _localizer[SharedResourceKeys.OrderStatusChangedBodyHtml,
                        notification.OrderId,
                        notification.NewStatus.ToString()
                    ];

                await _emailService.SendEmailAsync(
                    notification.UserEmail,
                    subject,
                    body);
            });
            return Task.CompletedTask;
        }
    }
}
