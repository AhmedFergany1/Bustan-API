using Bustan.Application.Common.Bases;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Text.Json.Serialization;


namespace Bustan.Application.Features.RagCollectionFiles.Commands.Models
{
    public record UploadRagCollectionFileCommand
        : IRequest<Response<string>>
    {
        public string Name { get; set; } = null!;
        public IFormFile File { get; set; } = null!;

        [JsonIgnore]
        public string RagCollectionId { get; set; } = string.Empty;
    }
}
