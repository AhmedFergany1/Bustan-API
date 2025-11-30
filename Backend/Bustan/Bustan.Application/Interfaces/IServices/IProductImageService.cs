using Bustan.Application.Features.ProductImages.Commands.Models;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IProductImageService
    {
        Task<bool> IsExistAsync(string id);
        Task<string> UploadProductImage(UploadProductImageCommand command);
        Task DeleteProductImage(DeleteProductImageCommand command);
        Task<string> UpdatePrimeProductImage(UpdatePrimeProductImageCommand command);
    }
}
