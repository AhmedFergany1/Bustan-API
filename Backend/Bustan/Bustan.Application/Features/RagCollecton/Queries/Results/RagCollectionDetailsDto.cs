namespace Bustan.Application.Features.RagCollecton.Queries.Results
{
    public class RagCollectionDetailsDto
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsPrimary { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string AdminId { get; set; } = null!;
    }
}
