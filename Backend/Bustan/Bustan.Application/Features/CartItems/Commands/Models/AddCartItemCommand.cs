using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.CartItems.Commands.Models
{
    public record AddCartItemCommand : IRequest<Response<string>>
    {
        [JsonIgnore]
        public string AppUserId { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string ProductId { get; set; }
    }
}
