using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Orders.Commands.Results;
using MediatR;

namespace Bustan.Application.Features.Orders.Queries.Models
{
    public record GetMyOrderByIdQuery(string OrderId) 
        : IRequest<Response<OrderDetailsDto>>
    {
    }
}
