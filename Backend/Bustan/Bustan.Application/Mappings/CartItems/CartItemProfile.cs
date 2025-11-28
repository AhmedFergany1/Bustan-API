using AutoMapper;

namespace Bustan.Application.Mappings.CartItems
{
    public partial class CartItemProfile : Profile
    {
        public CartItemProfile()
        {
            AddCartItemMapping();
            UpdateCartItemMapping();
            GetCartItemMapping();
        }
    }
}
