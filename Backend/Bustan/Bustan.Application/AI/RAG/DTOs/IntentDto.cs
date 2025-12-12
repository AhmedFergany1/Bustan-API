

namespace Bustan.Application.AI.RAG.DTOs
{
    public class IntentDto
    {
        public string Intent { get; set; } = "unknown";
        public string? Category { get; set; }
        public decimal? Budget { get; set; }
        public List<string>? Features { get; set; }
        public string? TargetPerson { get; set; }
    }
}
