using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Products.Commands.Models;
using Bustan.Application.Features.Products.Queries.Models;
using Bustan.Application.Features.Products.Queries.Results;
using Bustan.Domain.Entities;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IProductService
    {
        Task<bool> IfProductAvailableInStock(string id);
        Task<Offer?> GetMaxOfferAsync(string productId, string categoryId);
        //Task<bool> IsProductInStockAsync(string productId, int requiredQuantity);
        //ProductDto MapOfferWithProductDto(Offer? offer, ProductDto productDto);
        BaseProductDetailsDto MapOfferWithProductDto(
            Offer? offer, BaseProductDetailsDto productDto);
        //Task<ProductDto?> GetProductDtoByIdAsync(string productId);
        //Task<PaginatedResult<ProductDto>> GetProductDtoPaginatedResponse(GetProductListPaginatedQuery request);
        Task<bool> IsExistAsync(string id);
        Task<bool> IsNameExistAsync(string name, string? id = null);
        Task<string> AddAsync(AddProductCommand productCommand);
        Task UpdateAsync(UpdateProductCommand productCommand);
        Task DeleteAsync(string id);
        Task SoftDeleteAsync(string id);
        Task<PaginatedResult<AdminProductListDto>> GetAdminPaginatedAsync(
            GetAdminProductPaginatedQuery query);
        Task<PaginatedResult<UserProductListDto>> GetPublicPaginatedAsync(
            GetPublicProductPaginatedQuery query);
        Task<AdminProductDetailsDto> GetAdminProductDetailsAsync(
            string productId);
        Task<UserProductDetailsDto> GetPublicProductDetailsAsync(
            string productId);
        Task<string> UpdateProductNameAsync(
            UpdateProductNameCommand command);
    }
}
