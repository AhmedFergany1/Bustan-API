
using Bustan.Application.AI.RAG.DTOs;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IAdminHistoryService
    {
        Task<string> AddAdminHistoryAsync(string msg);
        Task AddAdminHistoryFromModelAsync(string msg);
        Task<List<ChatMessageDto>> GetChatMessage();
        Task DeleteAdminMessageAsunc(string msgId);
    }
}
