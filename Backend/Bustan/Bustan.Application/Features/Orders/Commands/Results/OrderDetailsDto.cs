

using Bustan.Domain.Enum;

namespace Bustan.Application.Features.Orders.Commands.Results
{
    public class OrderDetailsDto
    {
        public string Id { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalOrder { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal FinalOrder { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string? PdfUrl { get; set; }
        public List<OrderItemDetailsDto> Items { get; set; } = new();
    }
}