using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Authentication.Commands.Models
{
    public record SignInCommand : IRequest<Response<string>>
    {
        public string UserNameOrEmail { get; set; }
        public string Password { get; set; }
    }
}
