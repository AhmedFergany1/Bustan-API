using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.AppUsers.Command.Models
{
    public record DeleteAppUserCommand : IRequest<Response<string>>
    {
        public string Id { get; }
        public DeleteAppUserCommand(string id)
        {
            Id = id;
        }
    }
}
