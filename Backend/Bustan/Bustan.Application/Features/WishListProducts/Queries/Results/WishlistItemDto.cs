
using Bustan.Application.Features.Products.Queries.Results;

namespace Bustan.Application.Features.WishListProducts.Queries.Results
{
    public class WishlistItemDto
    {
        public string WishlistId { get; set; }
        public DateTime AddedAt { get; set; }
        public UserProductListDto ProductDto { get; set; }
    }
}
