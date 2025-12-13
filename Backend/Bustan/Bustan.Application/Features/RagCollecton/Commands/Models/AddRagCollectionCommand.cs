using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.RagCollecton.Commands.Models
{
    public record AddRagCollectionCommand
        : IRequest<Response<string>>
    {
        public string Name { get; init; } = null!;
        public string? Description { get; init; }
        public bool IsPrimary { get; set; } = false;
    }
}
