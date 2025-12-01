using AutoMapper;

namespace Bustan.Application.Mappings.Authentication
{
    public partial class AuthenticationProfile : Profile
    {
        public AuthenticationProfile()
        {
            RegisterAppUserMapping();
        }
    }
}
