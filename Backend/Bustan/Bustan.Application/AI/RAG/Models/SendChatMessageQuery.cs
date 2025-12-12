

using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.AI.RAG.Models
{
    public record SendChatMessageQuery(string Message)
        : IRequest<Response<string>>
    {

    }
}
