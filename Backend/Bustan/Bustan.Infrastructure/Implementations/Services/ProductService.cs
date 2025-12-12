using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bustan.Application.AI.RAG.DTOs;
using Bustan.Application.AI.RAG.Queue;
using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Products.Commands.Models;
using Bustan.Application.Features.Products.Enums;
using Bustan.Application.Features.Products.Queries.Models;
using Bustan.Application.Features.Products.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using Bustan.Domain.Enum;
using Bustan.Infrastructure.Persistence.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;
        private readonly IProductUpsertQueue _queue;

        public ProductService(
            IUnitOfWorkRepository unit, IMapper mapper,
            IProductUpsertQueue queue)
        {
            _unit = unit;
            _mapper = mapper;
            _queue = queue;
        }

        public async Task<bool> IfProductAvailableInStock(string id)
        {
            return await _unit.ProductRepository
                .FindAsync(p => p.Id == id && p.InStock > 0) != null;
        }
        public async Task<Offer?> GetMaxOfferAsync(
            string productId, string categoryId)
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
        public BaseProductDetailsDto MapOfferWithProductDto(
            Offer? offer, BaseProductDetailsDto productDto)
        {
            if (offer != null)
            {
                productDto.HasActiveOffer = true;
                productDto.OfferEndDate = offer.EndDate;
                productDto.OfferSource = offer.Type.ToString();
                productDto.DiscountPercent = offer.Discount;
                productDto.DiscountAmount = productDto.OriginalPrice * 
                    offer.Discount / 100;
                productDto.FinalPrice = productDto.OriginalPrice - 
                    (productDto.OriginalPrice * offer.Discount / 100);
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

            _queue.Enqueue(new ProductRagDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                //ShortDescription = product.ShortDescription,
                Price = product.SellingPrice,
                InStock = product.InStock
            });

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

            _queue.Enqueue(new ProductRagDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                //ShortDescription = product.ShortDescription,
                Price = product.SellingPrice,
                InStock = product.InStock
            });
        }
        
        public async Task SoftDeleteAsync(string id)
        {
            var product = await _unit.ProductRepository
                .GetByIdAsync(id) ?? throw new NotFoundException("Product", id);
            
            product.IsDeleted = true;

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

        public async Task<PaginatedResult<AdminProductListDto>> GetAdminPaginatedAsync(
            GetAdminProductPaginatedQuery query)
        {
            IQueryable<Product> queryableProducts = _unit.ProductRepository
                .FindAllAsQuarable(p => !p.IsDeleted);

            queryableProducts = ApplyAdminFilters(queryableProducts, query);

            if (query.HasActiveOffer == true)
                queryableProducts = await
                    ApplyActiveOfferFilterAsync(queryableProducts);

            queryableProducts = ApplyAdminSorting(
                queryableProducts,
                query.SortField,
                query.SortDirection);

            var paginated = await queryableProducts
                .AsNoTracking()
                .ProjectTo<AdminProductListDto>(_mapper.ConfigurationProvider)
                .ToPaginatedListAsync(query.PageNumber, query.PageSize);

            await ApplyAdminOffersAsync(paginated.Data);

            return paginated;
        }

        public async Task<PaginatedResult<UserProductListDto>> GetPublicPaginatedAsync(
            GetPublicProductPaginatedQuery query)
        {
            IQueryable<Product> queryableProducts = _unit.ProductRepository
                .FindAllAsQuarable(p => p.InStock > 0 && !p.IsDeleted);

            queryableProducts = ApplyUserFilters(queryableProducts, query);

            if (query.HasActiveOffer == true)
                queryableProducts = await
                    ApplyActiveOfferFilterAsync(queryableProducts);

            queryableProducts = ApplyUserSorting(
                queryableProducts,
                query.SortField,
                query.SortDirection);

            var paginated = await queryableProducts
                .ProjectTo<UserProductListDto>(_mapper.ConfigurationProvider)
                .ToPaginatedListAsync(query.PageNumber, query.PageSize);

            await ApplyUserOffersAsync(paginated.Data);

            return paginated;
        }

        public async Task<AdminProductDetailsDto> GetAdminProductDetailsAsync(
            string productId)
        {
            var product = await _unit.ProductRepository
                .GetByIdAsync(productId) ??
                throw new NotFoundException("Product", productId);

            var productDto = _mapper.Map<AdminProductDetailsDto>(product);

            var offer = await GetMaxOfferAsync(productId, product.CategoryId);

            MapOfferWithProductDto(offer, productDto);

            return productDto;
        }
        public async Task<UserProductDetailsDto> GetPublicProductDetailsAsync(
            string productId)
        {
            var product = await _unit.ProductRepository
                .GetByIdAsync(productId) ??
                throw new NotFoundException("Product", productId);

            var productDto = _mapper.Map<UserProductDetailsDto>(product);

            var offer = await GetMaxOfferAsync(productId, product.CategoryId);

            MapOfferWithProductDto(offer, productDto);

            return productDto;
        }


        public async Task<string> UpdateProductNameAsync(
            UpdateProductNameCommand command)
        {
            var product = await _unit.ProductRepository
                .GetByIdAsync(command.ProductId) ??
                throw new NotFoundException("Product", command.ProductId);

            product.Name = command.Name;
            product.UpdatedAt = DateTime.UtcNow;

            _unit.ProductRepository.Update(product);

            await _unit.CompleteAsync();

            _queue.Enqueue(new ProductRagDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                //ShortDescription = product.ShortDescription,
                Price = product.SellingPrice,
                InStock = product.InStock
            });

            return product.Id;
        }



        private IQueryable<Product> ApplyBaseFilters(
            IQueryable<Product> query, DateTime? from,
            DateTime? to, string? search, string? categoryId)
        {
            if (from.HasValue)
                query = query.Where(p => p.CreatedAt >= from.Value);

            if (to.HasValue)
                query = query.Where(p => p.CreatedAt <= to.Value);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.ToLower()
                .Contains(search.Trim()));

            if (!string.IsNullOrWhiteSpace(categoryId))
                query = query.Where(p => p.CategoryId == categoryId);

            return query;
        }

        private IQueryable<Product> ApplyAdminFilters(
            IQueryable<Product> query, 
            GetAdminProductPaginatedQuery queryDto)
        {
            query = ApplyBaseFilters(query, queryDto.FromDate,
                queryDto.ToDate, queryDto.SearchTerm, queryDto.CategoryId);

            if (queryDto.InStockOnly == true)
                query = query.Where(p => p.InStock > 0);

            return query;
        }

        private async Task<IQueryable<Product>> ApplyActiveOfferFilterAsync(
            IQueryable<Product> query)
        {
            var now = DateTime.UtcNow;
            var generalOffer = await _unit.OfferRepository
                .GetGeneralActiveOfferAsync();

            return query.Where(p =>
                (
                    p.OfferProducts.Any(op => 
                    op.Offer.IsDeleted == false &&
                    op.Offer.StartDate <= now &&
                    op.Offer.EndDate >= now && 
                    op.Offer.Type == OfferType.OnlyProduct)
                )

                || 
                (
                    p.CategoryId != null && p.OfferProducts.Any(op =>
                    op.Offer.IsDeleted == false &&
                    op.Offer.StartDate <= now && op.Offer.EndDate >= now &&
                    op.Offer.Type == OfferType.Category && 
                    op.Offer.CategoryId == p.CategoryId)
                )

                || generalOffer != null);
        }

        private IQueryable<Product> ApplyAdminSorting(
            IQueryable<Product> query, AdminProductSortField sortField,
            SortDirection sortDirection)
        {
            return sortField switch
            {
                AdminProductSortField.Name => sortDirection == SortDirection.Asc ?
                    query.OrderBy(p => p.Name) :
                    query.OrderByDescending(p => p.Name),
                AdminProductSortField.OriginalPrice => sortDirection == SortDirection.Asc ?
                    query.OrderBy(p => p.SellingPrice) :
                    query.OrderByDescending(p => p.SellingPrice),
                AdminProductSortField.InStock => sortDirection == SortDirection.Asc ?
                    query.OrderBy(p => p.InStock) :
                    query.OrderByDescending(p => p.InStock),
                AdminProductSortField.SoldQuantity => sortDirection == SortDirection.Asc ?
                    query.OrderBy(p => p.SoldQuantity) :
                    query.OrderByDescending(p => p.SoldQuantity),
                AdminProductSortField.ReviewsCount => sortDirection == SortDirection.Asc ?
                    query.OrderBy(p => p.ReviewsCount) :
                    query.OrderByDescending(p => p.ReviewsCount),
                AdminProductSortField.AverageRating => sortDirection == SortDirection.Asc ?
                    query.OrderBy(p => p.AverageRating) :
                    query.OrderByDescending(p => p.AverageRating),
                _ => sortDirection == SortDirection.Asc ?
                    query.OrderBy(p => p.CreatedAt) :
                    query.OrderByDescending(p => p.CreatedAt),
            };
        }

        private async Task ApplyAdminOffersAsync(
            IEnumerable<AdminProductListDto> products)
        {
            var offers = await _unit.OfferRepository
                .GetDictionariesActiveOffersAsync();

            foreach (var product in products)
            {
                int? discount = null;

                if (offers.ProductOffers
                    .TryGetValue(product.ProductId, out var p))
                    discount = p;
                else if (offers.CategoryOffers.TryGetValue(
                    product.CategoryId, out var c))
                    discount = c;
                else
                    discount = offers.GeneralOfferDiscount;

                product.HasActiveOffer = discount.HasValue;
                product.FinalPrice = discount.HasValue
                    ? product.OriginalPrice - (product.OriginalPrice * discount.Value / 100)
                    : product.OriginalPrice;
            }
        }

        private IQueryable<Product> ApplyUserFilters(
            IQueryable<Product> query, 
            GetPublicProductPaginatedQuery queryDto)
        {
            query = ApplyBaseFilters(query, queryDto.FromDate,
                queryDto.ToDate, queryDto.SearchTerm, queryDto.CategoryId);

            query = query.Where(p => p.InStock > 0);

            return query;
        }

        private IQueryable<Product> ApplyUserSorting(
            IQueryable<Product> query, UserProductSortField sortField,
            SortDirection sortDirection)
        {
            return sortField switch
            {
                UserProductSortField.Name => sortDirection == SortDirection.Asc ?
                    query.OrderBy(p => p.Name) :
                    query.OrderByDescending(p => p.Name),
                UserProductSortField.OriginalPrice => sortDirection == SortDirection.Asc ?
                    query.OrderBy(p => p.SellingPrice) :
                    query.OrderByDescending(p => p.SellingPrice),
                UserProductSortField.ReviewsCount => sortDirection == SortDirection.Asc ?
                    query.OrderBy(p => p.ReviewsCount) :
                    query.OrderByDescending(p => p.ReviewsCount),
                UserProductSortField.AverageRating => sortDirection == SortDirection.Asc ?
                    query.OrderBy(p => p.AverageRating) :
                    query.OrderByDescending(p => p.AverageRating),

                _ => sortDirection == SortDirection.Asc ?
                    query.OrderBy(p => p.CreatedAt) :
                    query.OrderByDescending(p => p.CreatedAt),
            };
        }

        private async Task ApplyUserOffersAsync(
            IEnumerable<UserProductListDto> products)
        {
            var offers = await _unit.OfferRepository
                .GetDictionariesActiveOffersAsync();

            foreach (var product in products)
            {
                int? discount = null;

                if (offers.ProductOffers.TryGetValue(product.ProductId, out var p))
                    discount = p;
                else if (offers.CategoryOffers.TryGetValue(
                    product.CategoryId, out var c))
                    discount = c;
                else
                    discount = offers.GeneralOfferDiscount;

                product.HasActiveOffer = discount.HasValue;
                product.FinalPrice = discount.HasValue
                    ? product.OriginalPrice - (product.OriginalPrice * discount.Value / 100)
                    : product.OriginalPrice;
            }
        }
    }
}
