using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.CartItems.Queries.Results;

namespace Bustan.Application.Features.Carts.Queries.Results
{
    public class CartDto
    {
        public string Id { get; set; }
        public decimal TotalPrice { get; set; }
        public CartItemsPaginatedResult<CartItemDto> CartItems { get; set; }
    }
}
