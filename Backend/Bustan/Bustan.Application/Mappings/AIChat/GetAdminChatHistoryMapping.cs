using Bustan.Application.AI.RAG.DTOs;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.AIChat
{
    public partial class AIChatProfile
    {
        private void GetAdminChatHistoryMapping()
        {
            CreateMap<AdminHistory, ChatMessageDto>();
        }
    }
}
