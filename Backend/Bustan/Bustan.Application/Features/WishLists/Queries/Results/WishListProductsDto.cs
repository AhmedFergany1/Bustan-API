using Bustan.Application.Features.WishListProducts.Queries.Results;


namespace Bustan.Application.Features.WishLists.Queries.Results
{
    public class WishListProductsDto
    {
        public string Id { get; set; }
        public string AppUserId { get; set; }
        public WishListPaginatedResult<WishlistItemDto> Items { get; set; }
    }
    
}
