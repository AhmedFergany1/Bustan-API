using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Orders.Commands.Dtos;
using Bustan.Application.Features.Orders.Commands.Results;
using MediatR;

namespace Bustan.Application.Features.Orders.Commands.Models
{
    public record AddOrderCommand : IRequest<Response<OrderDetailsDto>>
    {
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public decimal DeliveryFee { get; set; }
        public List<AddOrderItemDto> OrderItems { get; set; }
    }
}
