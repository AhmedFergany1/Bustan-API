using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.CartItems.Commands.Models
{
    public record UpdateCartItemCommand : IRequest<Response<string>>
    {
        [JsonIgnore]
        public string AppUserId { get; set; } = string.Empty;
        [JsonIgnore]
        public string ItemId { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
