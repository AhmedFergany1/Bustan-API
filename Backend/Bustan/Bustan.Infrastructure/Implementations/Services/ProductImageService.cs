using AutoMapper;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Features.ProductImages.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using FluentValidation;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class ProductImageService : IProductImageService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;

        public ProductImageService(
            IUnitOfWorkRepository unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.ProductImageRepository
                .IsExistByIdAsync(id);
        }

        public async Task<string> UploadProductImage(UploadProductImageCommand command)
        {
            var product = await _unit.ProductRepository
                .FindAsync(p => p.Id == command.ProductId, ["Images"]) ??
                throw new NotFoundException("Product", command.ProductId);

            var folderPath = Path.Combine(
                Directory.GetCurrentDirectory(), "wwwroot", "uploads", "products");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(command.ImageUrl.FileName)}";
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await command.ImageUrl.CopyToAsync(stream);
            }

            var productImage = new ProductImage
            {
                ProductId = command.ProductId,
                ImageUrl = $"/uploads/products/{fileName}",
                IsPrimary = command.IsPrimary
            };

            if (command.IsPrimary)
            {
                var exitingPrimary = product.Images
                    .FirstOrDefault(i => i.IsPrimary);

                if (exitingPrimary != null)
                    exitingPrimary.IsPrimary = false;
            } else
            {
                if (product.Images == null || !product.Images.Any(i => i.IsPrimary))
                    productImage.IsPrimary = true;
            }

            await _unit.ProductImageRepository.AddAsync(productImage);
            await _unit.CompleteAsync();

            return productImage.Id;
        }
        public async Task DeleteProductImage(DeleteProductImageCommand command)
        {
            var image = await _unit.ProductImageRepository
                .FindAsync(pi => pi.Id == command.ImageId) ??
                throw new NotFoundException("Image", command.ImageId);

            if (image.ProductId != command.ProductId)
                throw new ForbiddenException("Image", "Product");

            var folderPath = Path.Combine(
                Directory.GetCurrentDirectory(), "wwwroot", image.ImageUrl.TrimStart('/'));

            if (File.Exists(folderPath))
                File.Delete(folderPath);


            _unit.ProductImageRepository.Delete(image);
            await _unit.CompleteAsync();

            var product = await _unit.ProductRepository
                .FindAsync(p => p.Id == command.ProductId, ["Images"]) ??
                throw new NotFoundException("Product", command.ProductId);

            if (product.Images.Count != 0 && !product.Images.Any(i => i.IsPrimary))
            {
                product.Images.First().IsPrimary = true;
                _unit.ProductRepository.Update(product);
                await _unit.CompleteAsync();
            }
        }
        public async Task<string> UpdatePrimeProductImage(UpdatePrimeProductImageCommand command)
        {
            var image = await _unit.ProductImageRepository
                .FindAsync(pi => pi.Id == command.ImageId) ??
                throw new NotFoundException("Image", command.ImageId);

            if (image.ProductId != command.ProductId)
                throw new ForbiddenException("Image", "Product");

            var product = await _unit.ProductRepository
                .FindAsync(p => p.Id == command.ProductId, ["Images"]) ??
                throw new NotFoundException("Product", command.ProductId);

            var allImages = product.Images;

            if (command.IsPrimary)
            {
                var currentPrime = allImages.FirstOrDefault(i => i.IsPrimary);
                if (currentPrime != null)
                    currentPrime.IsPrimary = false;

                image.IsPrimary = true;

                _unit.ProductRepository.Update(product);
                await _unit.CompleteAsync();
                return command.ImageId;
            }

            if (!image.IsPrimary)
                return command.ImageId;

            if (allImages.Count == 1)
                throw new ValidationException("Product must have at least one primary image");

            image.IsPrimary = false;

            var newPrime = allImages.FirstOrDefault(i => i.Id != image.Id);
            newPrime!.IsPrimary = true;

            _unit.ProductRepository.Update(product);
            await _unit.CompleteAsync();

            return command.ImageId;
        }

    }
}
