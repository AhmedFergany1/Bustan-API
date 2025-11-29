

namespace Bustan.Application.Features.OfferProducts.Queries.Results
{
    public class OfferProductDto
    {
        public string ProductId { get; set; }
        public string Name { get; set; }

        public string CategoryName { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal FinalPrice { get; set; }

        public List<string> Images { get; set; }
    }
}
