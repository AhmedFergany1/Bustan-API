using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.WishListProducts.Queries.Models
{
    public record CheckProductInWishlistQuery(string ProductId)
        : IRequest<Response<bool>>
    {
    }
}
