namespace Bustan.Domain.Entities
{
    public class Wishlist
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string AppUserId { get; set; }
        public virtual AppUser AppUser { get; set; }
        public virtual ICollection<WishlistProduct> WishlistProducts { get; set; }
            = new HashSet<WishlistProduct>();
    }
}
