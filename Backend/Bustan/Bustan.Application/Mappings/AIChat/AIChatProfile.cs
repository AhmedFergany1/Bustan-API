

using AutoMapper;

namespace Bustan.Application.Mappings.AIChat
{
    public partial class AIChatProfile : Profile
    {
        public AIChatProfile()
        {
            GetUserChatHistoryMapping();
            GetAdminChatHistoryMapping();
        }
    }
}
