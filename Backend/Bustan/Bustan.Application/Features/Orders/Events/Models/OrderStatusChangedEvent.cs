

using Bustan.Domain.Enum;
using MediatR;

namespace Bustan.Application.Features.Orders.Events.Models
{
    public class OrderStatusChangedEvent : INotification
    {
        public string OrderId { get; init; }
        public string UserEmail { get; init; }
        public OrderStatus NewStatus { get; init; }
        public string UserLanguage { get; init; } // "en" or "ar"
        public DateTime OccurredAt { get; init; } = DateTime.UtcNow;

        public OrderStatusChangedEvent(string orderId, string userEmail, OrderStatus newStatus, string userLanguage)
        {
            OrderId = orderId;
            UserEmail = userEmail;
            NewStatus = newStatus;
            UserLanguage = userLanguage;
        }
    }
}
