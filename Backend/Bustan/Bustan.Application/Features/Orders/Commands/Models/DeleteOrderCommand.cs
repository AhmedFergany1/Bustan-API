using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Orders.Commands.Models
{
    public record DeleteOrderCommand(string OrderId)
        : IRequest<Response<string>>
    {
    }
}
