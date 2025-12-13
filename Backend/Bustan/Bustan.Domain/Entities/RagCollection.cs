

namespace Bustan.Domain.Entities
{
    public class RagCollection
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsPrimary { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string AdminId { get; set; } = null!;
        public virtual AppUser Admin { get; set; }
        public virtual ICollection<RagCollectionFile> Files { get; set; }
            = new HashSet<RagCollectionFile>();
    }
}
