

namespace Bustan.Application.Features.CartItems.Queries.Results
{
    public class CartItemDto
    {
        public string Id { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
        //public ProductDto Product { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
    }
}
