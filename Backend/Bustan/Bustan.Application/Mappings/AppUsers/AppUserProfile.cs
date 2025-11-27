using AutoMapper;

namespace Bustan.Application.Mappings.AppUsers
{
    public partial class AppUserProfile : Profile
    {
        public AppUserProfile()
        {
            AddAppUserMapping();
            UpdateAppUserMapping();
            GetAppUserMapping();
        }
    }
}
