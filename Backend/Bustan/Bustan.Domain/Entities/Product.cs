

namespace Bustan.Domain.Entities
{
    public class Product
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string Description { get; set; }

        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }

        public int InStock { get; set; }
        public int SoldQuantity { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public double AverageRating { get; set; }
        public int ReviewsCount { get; set; }
        public bool IsDeleted { get; set; } = false;

        public string CategoryId { get; set; }
        public virtual Category Category { get; set; }

        public string SupplierId { get; set; }
        public virtual Supplier Supplier { get; set; }

        public virtual ICollection<ProductImage> Images { get; set; } = new HashSet<ProductImage>();
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();
        public virtual ICollection<CartItem> CartItems { get; set; } = new HashSet<CartItem>();
        public virtual ICollection<WishlistProduct> WishlistProducts { get; set; }
            = new HashSet<WishlistProduct>();
        public virtual ICollection<Review> Reviews { get; set; } = new HashSet<Review>();
        public virtual ICollection<OfferProduct> OfferProducts { get; set; } = new HashSet<OfferProduct>();
    }
}
