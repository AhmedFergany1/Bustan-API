using Bustan.Domain.Enum;

namespace Bustan.Domain.Entities
{
    public class Order
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalOrder { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal FinalOrder { get; set; } // total + delivery
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string? PdfUrl { get; set; }
        public bool IsDeleted { get; set; } = false;
        public string AppUserId { get; set; }
        public virtual AppUser AppUser { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();
    }
}
