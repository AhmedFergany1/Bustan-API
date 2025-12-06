using Bustan.Application.Features.Categories.Queries.Results;
using Bustan.Application.Features.ProductImages.Queries.Results;


namespace Bustan.Application.Features.Products.Queries.Results
{
    public abstract class BaseProductDetailsDto
    {
        public string ProductId { get; set; }

        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string Description { get; set; }

        public decimal OriginalPrice { get; set; }
        public decimal? DiscountAmount { get; set; }
        public int? DiscountPercent { get; set; }
        public decimal FinalPrice { get; set; }

        public bool HasActiveOffer { get; set; }
        public string OfferSource { get; set; }
        public DateTime? OfferEndDate { get; set; }

        public List<ProductImageDto> Images { get; set; } = new();

        public CategoryDto Category { get; set; }

        public double AverageRating { get; set; }
        public int ReviewsCount { get; set; }

        public int InStock { get; set; }
    }

}
