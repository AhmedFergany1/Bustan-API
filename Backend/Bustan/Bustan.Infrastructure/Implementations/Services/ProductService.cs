using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Products.Commands.Models;
using Bustan.Application.Features.Products.Queries.Models;
using Bustan.Application.Features.Products.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Persistence.Extensions;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWorkRepository unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }
        public async Task<Offer?> GetMaxOfferAsync(string productId, string categoryId)
        {
            var productOffer = await _unit.OfferRepository
                .GetActiveOfferByProductAsync(productId);

            var categoryOffer = await _unit.OfferRepository
                .GetActiveOfferByCategoryAsync(categoryId);

            var generalOffer = await _unit.OfferRepository
                .GetGeneralActiveOfferAsync();

            var maxOffer =
                new[] { productOffer, categoryOffer, generalOffer }
                    .Where(o => o != null)
                    .OrderByDescending(o => o?.Discount)
                    .FirstOrDefault();

            return maxOffer;
        }
        public ProductDto MapOfferWithProductDto(Offer? offer, ProductDto productDto)
        {
            if (offer != null)
            {
                productDto.HasActiveOffer = true;
                productDto.OfferEndDate = offer.EndDate;
                productDto.OfferSource = offer.Type.ToString();
                productDto.DiscountPercent = offer.Discount;
                productDto.DiscountAmount = productDto.OriginalPrice * offer.Discount / 100;
                productDto.FinalPrice = productDto.OriginalPrice - (productDto.OriginalPrice * offer.Discount / 100);
            }
            else
            {
                productDto.HasActiveOffer = false;
                productDto.OfferEndDate = null;
                productDto.OfferSource = "None";
                productDto.DiscountPercent = null;
                productDto.DiscountAmount = null;
                productDto.FinalPrice = productDto.OriginalPrice;
            }
            return productDto;
        }

        public async Task<ProductDto?> GetProductDtoByIdAsync(string productId)
        {
            var product = await _unit.ProductRepository.GetByIdAsync(productId);
            if (product == null)
            {
                return null;
            }
            var productDto = _mapper.Map<ProductDto>(product);
            var offer = await GetMaxOfferAsync(product.Id, product.Category.Id);
            MapOfferWithProductDto(offer, productDto);
            return productDto;
        }
        public async Task<PaginatedResult<ProductDto>> GetProductDtoPaginatedResponse(GetProductListPaginatedQuery request)
        {
            IQueryable<Product> queryableProducts;

            if (request == null)
            {
                throw new Exception("Request Is Null!");
            }

            queryableProducts = string.IsNullOrWhiteSpace(request.SearchTerm) ?
             _unit.ProductRepository
                .FindAllAsQuarable()
             :
             _unit.ProductRepository
                .FindAllAsQuarable(p =>
                    p.Name.Contains(request.SearchTerm.Trim()) ||
                    p.Category.Name.Contains(request.SearchTerm.Trim())
                );

            queryableProducts = (request.OrderField.Trim().ToLower(), request.OrderBy.Trim().ToLower())
                switch
            {
                ("name", "asc") => queryableProducts.OrderBy(p => p.Name),
                ("name", "desc") => queryableProducts.OrderByDescending(p => p.Name),
                ("price", "asc") => queryableProducts.OrderBy(p => p.SellingPrice),
                ("price", "desc") => queryableProducts.OrderByDescending(p => p.SellingPrice),
                ("createdat", "asc") => queryableProducts.OrderBy(p => p.CreatedAt),
                ("createdat", "desc") => queryableProducts.OrderByDescending(p => p.CreatedAt),
                ("category", "asc") => queryableProducts.OrderBy(p => p.Category.Name),
                ("category", "desc") => queryableProducts.OrderByDescending(p => p.Category.Name),
                ("rating", "asc") => queryableProducts.OrderBy(p => p.Reviews.Any() ? p.Reviews.Average(r => r.Rating) : null),
                ("rating", "desc") => queryableProducts.OrderByDescending(p => p.Reviews.Any() ? p.Reviews.Average(r => r.Rating) : null),
                _ => queryableProducts.OrderByDescending(p => p.CreatedAt),
            };

            var paginated = await queryableProducts
                   .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
                   .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            foreach (var product in paginated.Data)
            {
                var offer = await GetMaxOfferAsync(product.Id, product.Category.Id);
                MapOfferWithProductDto(offer, product);
            }

            return paginated;
        }

        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.ProductRepository
                .IsExistByIdAsync(id);
        }

        public async Task<bool> IsNameExistAsync(string name, string? id = null)
        {
            if (id is not null)
            {
                return await _unit.ProductRepository
                .IsExistAsync(p => p.Name.Contains(name) && p.Id != id);
            }
            return await _unit.ProductRepository
                .IsExistAsync(p => p.Name.Contains(name));
        }

        public async Task<string> AddAsync(AddProductCommand productCommand)
        {
            var product = _mapper.Map<Product>(productCommand);

            await _unit.ProductRepository.AddAsync(product);
            await _unit.CompleteAsync();

            return product.Id;
        }

        public async Task UpdateAsync(UpdateProductCommand productCommand)
        {
            var product = await _unit.ProductRepository
                .GetByIdAsync(productCommand.Id) ?? 
                throw new NotFoundException("Product", productCommand.Id);
           
            _mapper.Map(productCommand, product);

            product.UpdatedAt = DateTime.UtcNow;

            _unit.ProductRepository.Update(product);
            await _unit.CompleteAsync();
        }
        public async Task DeleteAsync(string id)
        {
            var product = await _unit.ProductRepository
                .GetByIdAsync(id) ?? throw new NotFoundException("Product", id);
            
            _unit.ProductRepository.Delete(product);
            await _unit.CompleteAsync();
        }
    }
}
