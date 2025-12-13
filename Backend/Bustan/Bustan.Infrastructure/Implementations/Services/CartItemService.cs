using AutoMapper;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Features.CartItems.Commands.Models;
using Bustan.Application.Features.Products.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class CartItemService : ICartItemService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IProductService _productService;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public CartItemService(
            IUnitOfWorkRepository unit,
            IMapper mapper,
            IProductService productService,
            ICurrentUserService currentUserService)
        {
            _unit = unit;
            _mapper = mapper;
            _productService = productService;
            _currentUserService = currentUserService;
        }

        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.CartItemRepository
                .IsExistByIdAsync(id);
        }
        public async Task<bool> IsProductInCartAsync(
            string cartId, string prodId)
        {
            var cartExist = await _unit.CartItemRepository
                 .FindAsync(ci =>
                     ci.CartId == cartId &&
                     ci.ProductId == prodId
                 );

            return cartExist != null;
        }

        public async Task<UserProductDetailsDto> GetProductDetailsInCartAsync(
           string wishId)
        {
            var userId = _currentUserService.UserId;

            var cart = await _unit.CartRepository
                .FindAsync(c => c.AppUserId == userId) ??
                throw new NotFoundException("CartOfUser", userId);

            var ItemInWish = await _unit.CartItemRepository
                .FindAsync(ci => ci.Id == wishId &&
                    ci.CartId == cart.Id, ["Product"]) ??
                throw new NotFoundException("CartOfUser", userId);

            return await _productService
                .GetPublicProductDetailsAsync(ItemInWish.ProductId);
        }
        public async Task<string> AddCartItemAsync(
            AddCartItemCommand cartItemCommand)
        {
            var userId = _currentUserService.UserId;

            var cart = await _unit.CartRepository
                .FindAsync(c => c.AppUserId == userId, ["CartItems"])
                ?? throw new NotFoundException("CartOfUser", userId);

            var product = await _unit.ProductRepository
                .GetByIdAsync(cartItemCommand.ProductId)
                ?? throw new NotFoundException("Product", 
                    cartItemCommand.ProductId);

            var productExistBefore = await IsProductInCartAsync(
                cart.Id, product.Id);
            if (productExistBefore)
                throw new ConflictException("ProductExistInCart");


            var offer = await _productService
                .GetMaxOfferAsync(product.Id, product.CategoryId);

            var finalUnitPrice = product.SellingPrice;

            if (offer != null)
                finalUnitPrice = product.SellingPrice -
                    (product.SellingPrice * offer.Discount / 100);

            var cartItem = new CartItem
            {
                Quantity = cartItemCommand.Quantity,
                UnitPrice = finalUnitPrice,
                SubTotal = cartItemCommand.Quantity * finalUnitPrice,
                CartId = cart.Id,
                ProductId = product.Id,
            };

            await _unit.CartItemRepository.AddAsync(cartItem);

            cart.TotalPrice += cartItem.SubTotal;
            _unit.CartRepository.Update(cart);

            await _unit.CompleteAsync();

            return cartItem.Id;
        }

        public async Task UpdateCartItemAsync(UpdateCartItemCommand command)
        {
            var userId = _currentUserService.UserId;

            var cart = await _unit.CartRepository
                .FindAsync(c => c.AppUserId == userId, ["CartItems"])
                ?? throw new NotFoundException("CartOfUser", userId);

            var cartItem = await _unit.CartItemRepository
                .FindAsync(ci =>
                    ci.CartId == cart.Id &&
                    ci.Id == command.ItemId)
                ?? throw new NotFoundException("CartItem", command.ItemId);

            if (command.Quantity <= 0)
            {
                cart.TotalPrice -= cartItem.SubTotal;

                _unit.CartItemRepository.Delete(cartItem);
                _unit.CartRepository.Update(cart);

                await _unit.CompleteAsync();
                return;
            }

            var oldSubTotal = cartItem.SubTotal;

            cartItem.Quantity = command.Quantity;

            var newSubTotal = cartItem.Quantity * cartItem.UnitPrice;

            cartItem.SubTotal = newSubTotal;

            cart.TotalPrice = cart.TotalPrice - oldSubTotal + newSubTotal;

            _unit.CartItemRepository.Update(cartItem);
            _unit.CartRepository.Update(cart);

            await _unit.CompleteAsync();
        }


        public async Task DeleteCartItemAsync(string itemId)
        {
            var appUserId = _currentUserService.UserId;

            var cart = await _unit.CartRepository
                .FindAsync(c => c.AppUserId == appUserId, ["CartItems"])
                ?? throw new NotFoundException("CartOfUser", appUserId);

            var cartItem = await _unit.CartItemRepository
               .FindAsync(ci =>
                   ci.CartId == cart.Id &&
                   ci.Id == itemId)
               ?? throw new NotFoundException("CartItem", itemId);

            _unit.CartItemRepository.Delete(cartItem);

            cart.TotalPrice -= cartItem.SubTotal;
            _unit.CartRepository.Update(cart);

            await _unit.CompleteAsync();
        }

        public async Task<bool> CheckProductInCartItem(string productId)
        {
            var userId = _currentUserService.UserId;

            var cart = await _unit.CartRepository
                 .FindAsync(c => c.AppUserId == userId)
                 ?? throw new NotFoundException("CartOfUser", userId);

            var cartItem = await _unit.CartItemRepository
               .FindAsync(ci =>
                   ci.CartId == cart.Id &&
                   ci.ProductId == productId);

            return cartItem != null;
        }
    }
}
