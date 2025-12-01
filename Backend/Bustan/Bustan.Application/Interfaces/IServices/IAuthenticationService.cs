using Bustan.Domain.Entities;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IAuthenticationService
    {
        string GetJWTTokenAsync(AppUser appUser, IList<string>? roles);
    }
}
