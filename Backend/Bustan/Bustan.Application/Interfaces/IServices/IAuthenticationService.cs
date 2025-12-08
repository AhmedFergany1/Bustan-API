using Bustan.Application.Features.AppUsers.Command.Models;
using Bustan.Application.Features.Authentication.Commands.Models;
using Bustan.Application.Features.Authentication.Queries.Models;
using Bustan.Domain.Entities;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IAuthenticationService
    {
        Task<string?> RegisterUserAsync(RegisterAppUserCommand command);
        string GetJWTTokenAsync(AppUser appUser, IList<string>? roles);
        Task<string> ConfirmEmailAsync(ConfirmEmailQuery query);
        Task<string> ResendConfirmationAsync(string email);
    }
}
