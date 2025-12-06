using Bustan.Application.Features.CartItems.Commands.Models;

namespace Bustan.Application.Interfaces.IServices
{
    public interface ICartItemService
    {
        Task<bool> IsExistAsync(string id);
        Task<string> AddCartItemAsync(AddCartItemCommand cartItemCommand);
        Task UpdateCartItemAsync(UpdateCartItemCommand cartItemCommand);
        Task DeleteCartItemAsync(string itemId);
        Task<bool> CheckProductInCartItem(string productId);
    }
}
