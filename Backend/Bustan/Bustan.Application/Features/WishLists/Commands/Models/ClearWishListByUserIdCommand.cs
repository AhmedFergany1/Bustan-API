using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.WishLists.Commands.Models
{
    public record ClearWishListByUserIdCommand()
        : IRequest<Response<string>>
    {
    }
}
