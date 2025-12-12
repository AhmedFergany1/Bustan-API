using Bustan.Application.Common.Bases;
using MediatR;


namespace Bustan.Application.AI.RAG.Models
{
    public record AskRag(string Question, string CollectionName)
        : IRequest<Response<string>>
    {
    }
}
