using Bustan.Domain.Enum;

namespace Bustan.Application.Features.Offers.Queries.Results
{
    public class OfferDto
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Discount { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }
        public string Type { get; set; }

        // for Category type
        public string? CategoryId { get; set; }
        public string? CategoryName { get; set; }

    }
}
