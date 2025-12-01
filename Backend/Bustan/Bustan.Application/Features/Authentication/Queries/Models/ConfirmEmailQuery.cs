using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Authentication.Queries.Models
{
    public record ConfirmEmailQuery : IRequest<Response<string>>
    {
        public string UserId { get; set; }
        public string Code { get; set; }
    }
}