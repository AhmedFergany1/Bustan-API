using Bustan.Application.Features.AppUsers.Command.Models;
using Bustan.Application.Features.AppUsers.Queries.Results;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.AppUsers
{
    public partial class AppUserProfile
    {
        private void GetAppUserMapping()
        {
            CreateMap<AppUser, AppUserDto>();
        }
    }
}
