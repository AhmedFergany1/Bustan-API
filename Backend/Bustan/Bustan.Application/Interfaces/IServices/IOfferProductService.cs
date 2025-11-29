using Bustan.Application.Features.OfferProducts.Commands.Models;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IOfferProductService
    {
        Task<bool> IsExistAsync(string id);
        Task AddProductsToOfferAsync(AddProductsToOfferCommand request);
        Task DeleteProductFromOfferAsync(DeleteProductFromOfferCommand request);
    }
}
