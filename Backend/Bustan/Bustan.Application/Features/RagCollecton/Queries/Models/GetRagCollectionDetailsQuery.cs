using Bustan.Application.Common.Bases;
using Bustan.Application.Features.RagCollecton.Queries.Results;
using MediatR;


namespace Bustan.Application.Features.RagCollecton.Queries.Models
{
    public record GetRagCollectionDetailsQuery(string RagId) 
        : IRequest<Response<RagCollectionDetailsDto>>
    {
    }
}
