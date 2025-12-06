using Bustan.Domain.Enums;

namespace Bustan.Application.Features.Reviews.Queries.Results
{
    public class ReviewAdminListDto
    {
        public string Id { get; set; } = null!;

        public int Rating { get; set; }
        public ReviewStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public string ProductName { get; set; } = null!;
        public string UserName { get; set; } = null!;
    }
}
