using AutoMapper;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Features.OfferProducts.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using Bustan.Domain.Enum;
using FluentValidation;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class OfferProductService : IOfferProductService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;

        public OfferProductService(IUnitOfWorkRepository unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.OfferProductRepository
                .IsExistByIdAsync(id);
        }

        public async Task AddProductsToOfferAsync(
            AddProductsToOfferCommand request)
        {
            var offer = await _unit.OfferRepository
                .FindAsync(o =>
                    o.IsDeleted == false &&
                    o.Id == request.OfferId, ["OfferProducts"]) ??
                throw new NotFoundException("Offer", request.OfferId);

            if (offer.Type != OfferType.OnlyProduct)
                throw new ConflictException("OnlyProductAssignManual");

            var products = await _unit.ProductRepository
                .GetByIdsAsync(request.ProductIds);

            if (products.Count != request.ProductIds.Count)
                throw new BadRequestException("SomeProductsDoNotExist");

            // 4) Prevent duplicates
            var existingIds = offer.OfferProducts
                .Select(op => op.ProductId)
                .ToHashSet();

            var newProducts = products
                .Where(p => !existingIds.Contains(p.Id))
                .ToList();

            if (newProducts.Count == 0)
                throw new BadRequestException("AllProductsAssignedAlready");


            foreach (var p in newProducts)
            {
                offer.OfferProducts.Add(new OfferProduct
                {
                    OfferId = offer.Id,
                    ProductId = p.Id
                });
            }

            await _unit.CompleteAsync();
        }

        public async Task DeleteProductFromOfferAsync(
            DeleteProductFromOfferCommand request)
        {
            var product = await _unit.ProductRepository
                .GetByIdAsync(request.ProductId)
                ?? throw new NotFoundException("Product", request.ProductId);

            var offer = await _unit.OfferRepository
                .FindAsync(o => 
                    o.IsDeleted == false &&
                    o.Id == request.OfferId,
                    ["OfferProducts"])
                ?? throw new NotFoundException("Offer", request.OfferId);

            if (offer.Type != OfferType.OnlyProduct)
                throw new ConflictException("ProductCannotRemoveFromOffer");

            var productInOffer = offer.OfferProducts
                .FirstOrDefault(op => op.ProductId == request.ProductId)
                ?? throw new NotFoundException("OfferProduct", request.ProductId);

            _unit.OfferProductRepository.Delete(productInOffer);
            await _unit.CompleteAsync();
        }

    }
}
