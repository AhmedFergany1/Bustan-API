using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.CartItems.Commands.Models
{
    public record UpdateCartItemCommand : IRequest<Response<string>>
    {
        [JsonIgnore]
        public string Id { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
