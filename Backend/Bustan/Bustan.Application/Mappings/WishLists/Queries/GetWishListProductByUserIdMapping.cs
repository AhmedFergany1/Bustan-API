
using Bustan.Application.Features.WishLists.Queries.Results;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.WishLists
{
    public partial class WishListProfile
    {
        private void GetWishListProductByUserIdMapping()
        {
            CreateMap<Wishlist, WishListProductsDto>();
        }
    }
}
