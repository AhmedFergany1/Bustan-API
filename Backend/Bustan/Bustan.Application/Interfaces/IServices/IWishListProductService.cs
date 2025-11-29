using Bustan.Application.Features.WishListProducts.Commands.Models;
using Bustan.Application.Features.WishListProducts.Queries.Models;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IWishListProductService
    {
        Task<bool> IsExistAsync(string id);
        Task<string> AddWishListProductAsync(AddWishListProductCommand command);
        Task DeleteWishListProductAsync(DeleteWishListProductCommand command);
        Task<bool> CheckProductInWishlist(CheckProductInWishlistQuery query);
    }
}
