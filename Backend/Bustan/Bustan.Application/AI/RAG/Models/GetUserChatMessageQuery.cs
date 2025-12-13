using Bustan.Application.AI.RAG.DTOs;
using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.AI.RAG.Models
{
    public record GetUserChatMessageQuery
        : IRequest<Response<List<ChatMessageDto>>>
    {
    }
}
