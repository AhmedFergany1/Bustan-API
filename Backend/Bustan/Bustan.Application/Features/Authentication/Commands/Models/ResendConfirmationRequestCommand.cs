using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Authentication.Commands.Models
{
    public record ResendConfirmationRequestCommand(string Email)
        : IRequest<Response<string>>
    {
    }
}
