using Bustan.Application.Common.Bases;
using MediatR;


namespace Bustan.Application.Features.RagCollecton.Commands.Models
{
    public record DeleteRagCollectionCommand(string RagCollectonId)
        : IRequest<Response<string>>
    {
    }
}
