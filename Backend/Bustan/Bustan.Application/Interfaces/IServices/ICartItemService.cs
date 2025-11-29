

using Bustan.Application.Features.CartItems.Commands.Models;
using Bustan.Application.Features.CartItems.Queries.Models;

namespace Bustan.Application.Interfaces.IServices
{
    public interface ICartItemService
    {
        Task<bool> IsExistAsync(string id);
        Task<string> AddCartItemAsync(AddCartItemCommand cartItemCommand);
        Task UpdateCartItemAsync(UpdateCartItemCommand cartItemCommand);
        Task DeleteCartItemAsync(string appUserId, string itemId);
        Task<bool> CheckProductInCartItem(CheckProductInCartItemQuery query);
    }
}
