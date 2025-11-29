using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.WishLists.Commands.Models
{
    public record ClearWishListByUserIdCommand(string AppUserId)
        : IRequest<Response<string>>
    {
    }
}
