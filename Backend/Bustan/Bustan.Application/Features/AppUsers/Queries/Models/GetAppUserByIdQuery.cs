using Bustan.Application.Common.Bases;
using Bustan.Application.Features.AppUsers.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.AppUsers.Queries.Models
{
    public record GetAppUserByIdQuery : IRequest<Response<AppUserDto>>
    {
        public string Id { get;}
        public GetAppUserByIdQuery(string id)
        {
            Id = id;
        }
    }
}
