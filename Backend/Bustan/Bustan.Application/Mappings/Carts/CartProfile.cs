using AutoMapper;


namespace Bustan.Application.Mappings.Carts
{
    public partial class CartProfile : Profile
    {
        public CartProfile()
        {
            GetCartItemsMapping();
        }
    }
}
