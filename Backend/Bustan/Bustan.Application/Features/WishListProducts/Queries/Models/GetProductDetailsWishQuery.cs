using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Products.Queries.Results;
using Bustan.Application.Features.WishListProducts.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.WishListProducts.Queries.Models
{
    public record GetProductDetailsWishQuery(string WishId)
        :IRequest<Response<UserProductDetailsDto>>
    {
    }
}
