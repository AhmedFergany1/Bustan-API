

namespace Bustan.Application.Features.Orders.Commands.Results
{
    public class OrderItemDetailsDto
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal FinalUnitPrice { get; set; }
        public decimal SubTotal { get; set; }
        public decimal FinalSubTotal { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountAmount { get; set; }
    }
}