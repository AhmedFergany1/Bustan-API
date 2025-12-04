using Bustan.Application.Common.Bases;
using Bustan.Domain.Enum;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.Orders.Commands.Models
{
    public record UpdateOrderStatusCommand : IRequest<Response<string>>
    {
        [JsonIgnore]
        public string OrderId { get; set; } = string.Empty;
        public OrderStatus NewStatus { get; set; }
    }
}
