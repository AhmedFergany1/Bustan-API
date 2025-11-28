using Bustan.Application.Features.Carts.Queries.Models;
using Bustan.Application.Features.Carts.Queries.Results;

namespace Bustan.Application.Interfaces.IServices
{
    public interface ICartService
    {
        Task<bool> IsExistAsync(string id);
        Task ClearCartByUserId(string userId);
        Task<CartDto> GetCartWithPaginatedItems(GetCartItemsPaginatedByUserId request);
    }
}
