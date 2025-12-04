using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.CartItems.Commands.Models
{
    public record AddCartItemCommand : IRequest<Response<string>>
    {
        public int Quantity { get; set; }
        public string ProductId { get; set; }
    }
}
