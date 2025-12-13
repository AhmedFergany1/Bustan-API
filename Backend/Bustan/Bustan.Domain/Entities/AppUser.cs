using Microsoft.AspNetCore.Identity;

namespace Bustan.Domain.Entities
{
    public class AppUser : IdentityUser
    {
        public string FName { get; set; }
        public string LName { get; set; }
        public string City { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsBlocked { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        public virtual Wishlist Wishlist { get; set; }
        public virtual Cart Cart { get; set; }
        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
        public virtual ICollection<Review> Reviews { get; set; } = new HashSet<Review>();
        public virtual ICollection<AdminHistory> AdminHistories { get; set; } = new HashSet<AdminHistory>();
        public virtual ICollection<UserHistory> UserHistories { get; set; } = new HashSet<UserHistory>();
        public virtual ICollection<RagCollection> RagCollections { get; set; } = new HashSet<RagCollection>();
    }
}
