namespace Bustan.Domain.Entities
{
    public class WishlistProduct
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
        public string ProductId { get; set; }
        public virtual Product Product { get; set; }
        public string WishlistId { get; set; }
        public virtual Wishlist Wishlist { get; set; }
    }
}
