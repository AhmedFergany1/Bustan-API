
using Bustan.Application.AI.RAG.DTOs;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IUserHistoryService
    {
        Task<List<ChatMessageDto>> AddUserHistoryAsync(string msg);
        Task AddUserHistoryFromModelAsync(string msg);
        Task<List<ChatMessageDto>> GetChatMessage();
        Task DeleteUserMessageAsunc(string msgId);
    }
}
