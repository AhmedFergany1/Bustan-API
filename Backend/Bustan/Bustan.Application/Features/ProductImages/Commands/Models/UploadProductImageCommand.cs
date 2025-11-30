using Bustan.Application.Common.Bases;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.ProductImages.Commands.Models
{
    public record UploadProductImageCommand : IRequest<Response<string>>
    {
        [JsonIgnore]
        public string ProductId { get; set; } = string.Empty;
        public bool IsPrimary { get; set; } = false;
        public IFormFile ImageUrl { get; set; } = null!;
    }
}
