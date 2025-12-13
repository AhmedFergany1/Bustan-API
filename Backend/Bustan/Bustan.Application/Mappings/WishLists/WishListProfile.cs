using AutoMapper;

namespace Bustan.Application.Mappings.WishLists
{
    public partial class WishListProfile: Profile
    {
        public WishListProfile()
        {
            GetWishListProductByUserIdMapping();
            GetWishlistItemMapping();
            GetWishListPaginatedMapping();
        }
    }
}
