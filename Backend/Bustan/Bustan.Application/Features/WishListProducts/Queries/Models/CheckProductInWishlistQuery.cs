using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.WishListProducts.Queries.Models
{
    public record CheckProductInWishlistQuery(string AppUserId, string ProductId)
        : IRequest<Response<bool>>
    {
    }
}
