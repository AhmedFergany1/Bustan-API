using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.AppUsers.Command.Models
{
    public record SoftDeleteAppUserCommand : IRequest<Response<string>>
    {
        public string Id { get; }
        public SoftDeleteAppUserCommand(string id)
        {
            Id = id;
        }
    }
}
