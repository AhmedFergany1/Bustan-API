using AutoMapper;
using Bustan.Application.Features.Carts.Queries.Results;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.Carts
{
    public partial class CartProfile : Profile
    {
        private void GetCartItemsMapping()
        {
            CreateMap<Cart, CartDto>();
        }
    }
}
