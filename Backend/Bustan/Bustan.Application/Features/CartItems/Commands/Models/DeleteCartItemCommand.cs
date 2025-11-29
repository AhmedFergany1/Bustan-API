using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.CartItems.Commands.Models
{
    public record DeleteCartItemCommand(string AppUserId, string ItemId)
        : IRequest<Response<string>>
    {
    }
}
