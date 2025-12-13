

namespace Bustan.Domain.Entities
{
    public class RagCollectionFile
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = null!;
        public string FileUrl { get; set; } = null!;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string RagCollectionId { get; set; } = null!;
        public virtual RagCollection Collection { get; set; }
    }
}
