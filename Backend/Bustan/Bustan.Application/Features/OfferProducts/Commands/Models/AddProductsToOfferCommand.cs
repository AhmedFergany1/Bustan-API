using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.OfferProducts.Commands.Models
{
    public record AddProductsToOfferCommand : IRequest<Response<string>>
    {
        [JsonIgnore]
        public string OfferId { get; set; } = string.Empty;
        public List<string> ProductIds { get; set; } = new();
    }
}
