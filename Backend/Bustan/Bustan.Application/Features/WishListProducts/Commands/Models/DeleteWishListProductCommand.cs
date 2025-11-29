using Bustan.Application.Common.Bases;
using MediatR;


namespace Bustan.Application.Features.WishListProducts.Commands.Models
{
    public record DeleteWishListProductCommand(string ProductId,string AppUserId)
        : IRequest<Response<string>>
    {
    }
}
