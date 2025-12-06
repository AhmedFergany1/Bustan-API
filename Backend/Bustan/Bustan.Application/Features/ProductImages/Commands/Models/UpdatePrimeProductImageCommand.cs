using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.ProductImages.Commands.Models
{
    public record UpdatePrimeProductImageCommand
        : IRequest<Response<string>>
    {
        [JsonIgnore]
        public string ProductId { get; set; } = string.Empty;
        [JsonIgnore]
        public string ImageId { get; set; } = string.Empty;
        public bool IsPrimary { get; set; } = false;
    }
}
