namespace Bustan.Domain.Entities
{
    public class AdminHistory
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string AdminId { get; set; } = null!;
        public AppUser Admin { get; set; } = null!;

        public string Role { get; set; } = null!;
        public string Content { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
