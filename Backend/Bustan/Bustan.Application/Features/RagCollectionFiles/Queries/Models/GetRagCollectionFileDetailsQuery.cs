

using Bustan.Application.Common.Bases;
using Bustan.Application.Features.RagCollectionFiles.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.RagCollectionFiles.Queries.Models
{
    public record GetRagCollectionFileDetailsQuery(string FileId)
        : IRequest<Response<RagCollectionFileDetailsDto>>
    {
    }
}
