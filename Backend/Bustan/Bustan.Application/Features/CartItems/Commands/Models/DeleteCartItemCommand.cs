using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.CartItems.Commands.Models
{
    public record DeleteCartItemCommand : IRequest<Response<string>>
    {
        public string Id { get; set; }
        public DeleteCartItemCommand(string id)
        {
            Id = id;
        }
    }
}
