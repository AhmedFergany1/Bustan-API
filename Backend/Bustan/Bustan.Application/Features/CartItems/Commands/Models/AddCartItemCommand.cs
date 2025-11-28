using Bustan.Application.Common.Bases;
using Bustan.Domain.Entities;
using MediatR;

namespace Bustan.Application.Features.CartItems.Commands.Models
{
    public record AddCartItemCommand : IRequest<Response<string>>
    {
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string CartId { get; set; }
        public string ProductId { get; set; }
    }
}
