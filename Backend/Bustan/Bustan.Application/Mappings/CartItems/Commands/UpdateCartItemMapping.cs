using AutoMapper;
using Bustan.Application.Features.CartItems.Commands.Models;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.CartItems
{
    public partial class CartItemProfile
    {
        private void UpdateCartItemMapping()
        {
            CreateMap<UpdateCartItemCommand, CartItem>();
        }
    }
}
