using AutoMapper;
using Bustan.Application.Features.CartItems.Queries.Results;
using Bustan.Application.Features.Carts.Queries.Results;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.CartItems
{
    public partial class CartItemProfile : Profile
    {
        private void GetCartItemMapping()
        {
            CreateMap<CartItem, CartItemDto>()
                .ForMember(
                des => des.ProductName,
                opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(
                des => des.CategoryName,
                opt => opt.MapFrom(src => src.Product.Category.Name));
        }
    }
}
