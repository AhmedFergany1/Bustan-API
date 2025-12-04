

namespace Bustan.Application.Features.Orders.Commands.Dtos
{
    public class AddOrderItemDto
    {
        public string ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal ClientFinalUnitPrice { get; set; }
    }
}
