using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Authentication.Commands.Models
{
    public record RegisterAppUserCommand : IRequest<Response<string>>
    {
        public string FName { get; set; }
        public string LName { get; set; }
        public string UserName { get; set; }
        public string City { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
