using Bustan.Application.Features.AppUsers.Command.Models;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.AppUsers
{
    public partial class AppUserProfile
    {
        private void UpdateAppUserMapping()
        {
            CreateMap<UpdateAppUserCommand, AppUser>();
        }
    }
}
