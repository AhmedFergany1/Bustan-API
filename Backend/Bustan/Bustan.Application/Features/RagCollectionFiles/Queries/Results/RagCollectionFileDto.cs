

namespace Bustan.Application.Features.RagCollectionFiles.Queries.Results
{
    public class RagCollectionFileDto
    {
        public string Id { get; set; }
        public string Name { get; set; } = null!;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public string RagCollectionId { get; set; } = null!;
    }
}
