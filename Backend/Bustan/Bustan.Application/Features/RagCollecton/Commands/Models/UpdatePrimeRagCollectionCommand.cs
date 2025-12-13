using Bustan.Application.Common.Bases;
using MediatR;


namespace Bustan.Application.Features.RagCollecton.Commands.Models
{
    public record UpdatePrimeRagCollectionCommand(string RagId)
        : IRequest<Response<string>>
    {
    }
}
