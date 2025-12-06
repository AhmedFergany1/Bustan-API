using Bustan.Domain.Enums;

namespace Bustan.Application.Features.Reviews.Queries.Results
{
    public class ReviewAdminDetailsDto
    {
        public string Id { get; set; } = null!;

        public int Rating { get; set; }
        public string? Comment { get; set; }

        public ReviewStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }

        public string ProductId { get; set; } = null!;
        public string ProductName { get; set; } = null!;

        public string AppUserId { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string UserEmail { get; set; } = null!;
    }
}
