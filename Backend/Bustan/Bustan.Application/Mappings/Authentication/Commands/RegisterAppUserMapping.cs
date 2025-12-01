using AutoMapper;
using Bustan.Application.Features.Authentication.Commands.Models;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.Authentication
{
    public partial class AuthenticationProfile : Profile
    {
        private void RegisterAppUserMapping()
        {
            CreateMap<RegisterAppUserCommand, AppUser>();
        }
    }
}
