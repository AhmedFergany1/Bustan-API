using Bustan.Application.Common.Bases;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.Categories.Commands.Models
{
    public record UpdateCategoryCommand : IRequest<Response<string>>
    {
        [JsonIgnore]
        public string Id { get; set; } = string.Empty;
        public string Name { get; init; }
        public IFormFile File { get; init; }
    }
}
