
namespace Bustan.Application.Features.Reviews.Queries.Results
{
    public class ReviewPublicDto
    {
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public string UserName { get; set; } = null!;
    }
}
