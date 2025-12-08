using Bustan.Domain.Enums;

namespace Bustan.Domain.Entities
{
    public class Review
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? EditedAt { get; set; }
        public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
        public bool IsDeleted { get; set; } = false;
        public string ProductId { get; set; }
        public virtual Product Product { get; set; }
        public string AppUserId { get; set; }
        public virtual AppUser AppUser { get; set; }
    }

}
