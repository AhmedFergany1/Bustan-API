using MediatR;


namespace Bustan.Application.Features.RagCollectionFiles.Queries.Models
{
    public record OpenRagCollectionFileQuery(string FileId)
        :IRequest<string>
    {
    }
}
