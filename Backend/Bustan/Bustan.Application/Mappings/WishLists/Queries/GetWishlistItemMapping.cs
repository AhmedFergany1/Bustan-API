using Bustan.Application.Features.WishListProducts.Queries.Results;
using Bustan.Application.Features.WishLists.Queries.Results;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.WishLists
{
    public partial class WishListProfile
    {
        private void GetWishlistItemMapping()
        {
            CreateMap<Wishlist, WishlistItemDto>()
                .ForMember(
                    dest => dest.WishlistId,
                    opt => opt.MapFrom(src => src.Id));
        }
    }
}
