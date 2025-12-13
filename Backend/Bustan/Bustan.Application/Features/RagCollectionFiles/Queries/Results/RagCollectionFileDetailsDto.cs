

namespace Bustan.Application.Features.RagCollectionFiles.Queries.Results
{
    public class RagCollectionFileDetailsDto
    {
        public string Id { get; set; }
        public string Name { get; set; } = null!;
        //public string FileUrl { get; set; } = null!;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string RagCollectionId { get; set; } = null!;
        public string RagCollectionName { get; set; } = null!;
    }
}
