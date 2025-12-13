using Bustan.Application.AI.RAG.DTOs;
using Bustan.Application.Common.Bases;
using MediatR;


namespace Bustan.Application.AI.Analysis.Models
{
    public record GetAdminMessagesQuery 
        : IRequest<Response<List<ChatMessageDto>>>
    {
    }
}
