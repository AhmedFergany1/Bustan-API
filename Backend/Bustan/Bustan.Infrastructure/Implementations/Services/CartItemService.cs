using AutoMapper;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Features.CartItems.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class CartItemService : ICartItemService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;

        public CartItemService(IUnitOfWorkRepository unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.CartItemRepository
                .IsExistByIdAsync(id);
        }

        public async Task<string> AddCartItemAsync(AddCartItemCommand cartItemCommand)
        {
            var cartItem = _mapper.Map<CartItem>(cartItemCommand);

            cartItem.SubTotal = cartItem.Quantity * cartItem.UnitPrice;

            await _unit.CartItemRepository.AddAsync(cartItem);

            var cart = await _unit.CartRepository.GetByIdAsync(cartItem.CartId) ??
                throw new NotFoundException("Cart", cartItem.CartId);

            cart.TotalPrice += cartItem.SubTotal;
            _unit.CartRepository.Update(cart);

            await _unit.CompleteAsync();

            return cartItem.Id;
        }

        public async Task UpdateCartItemAsync(UpdateCartItemCommand cartItemCommand)
        {
            var cartItem = await _unit.CartItemRepository
                .GetByIdAsync(cartItemCommand.Id) ??
                throw new NotFoundException("CartItem", cartItemCommand.Id);

            _mapper.Map(cartItemCommand, cartItem);

            if(cartItem.Quantity <= 0)
            {
                _unit.CartItemRepository.Delete(cartItem);

                var cart = await _unit.CartRepository.GetByIdAsync(cartItem.CartId) ??
                    throw new NotFoundException("Cart", cartItem.CartId);

                cart.TotalPrice -= cartItem.SubTotal;
                _unit.CartRepository.Update(cart);
            }
            else
            {
                cartItem.SubTotal = cartItem.Quantity * cartItem.UnitPrice;
                _unit.CartItemRepository.Update(cartItem);

                var cart = await _unit.CartRepository.GetByIdAsync(cartItem.CartId) ??
                    throw new NotFoundException("Cart", cartItem.CartId);

                cart.TotalPrice -= cartItem.SubTotal;
                _unit.CartRepository.Update(cart);
            }

            await _unit.CompleteAsync();
        }

        public async Task DeleteCartItemAsync(string id)
        {
            var cartItem = await _unit.CartItemRepository
                .GetByIdAsync(id) ??
                throw new NotFoundException("CartItem", id);

            _unit.CartItemRepository.Delete(cartItem);

            var cart = await _unit.CartRepository.GetByIdAsync(cartItem.CartId) ??
                    throw new NotFoundException("Cart", cartItem.CartId);

            cart.TotalPrice -= cartItem.SubTotal;
            _unit.CartRepository.Update(cart);

            await _unit.CompleteAsync();
        }
    }
}
