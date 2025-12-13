using Bustan.Application.Features.Products.Queries.Results;
using Bustan.Application.Features.WishLists.Queries.Models;
using Bustan.Application.Features.WishLists.Queries.Results;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IWishListService
    {
        Task<bool> IsExistAsync(string id);
        Task<WishListProductsDto> GetWishListWithPaginatedItems(GetWishListProductsPaginatedQuery request);
        Task ClearWishListByUserId();
    }
}
