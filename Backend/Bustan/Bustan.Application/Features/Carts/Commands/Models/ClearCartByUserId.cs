using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Carts.Commands.Models
{
    public record ClearCartByUserId : IRequest<Response<string>>
    {
    }
}
