using Bustan.Domain.Enum;

namespace Bustan.Application.Features.Orders.Queries.Results
{
    public class OrderDto
    {
        public string Id { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal FinalOrder { get; set; }
    }
}
