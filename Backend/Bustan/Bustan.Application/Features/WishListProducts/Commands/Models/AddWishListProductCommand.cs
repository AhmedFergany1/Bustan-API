using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;


namespace Bustan.Application.Features.WishListProducts.Commands.Models
{
    public record AddWishListProductCommand : IRequest<Response<string>>
    {
        [JsonIgnore]
        public string AppUserId { get; set; } = string.Empty;
        public string ProductId { get; set; }
    }
}
