using Bustan.Application.Features.Categories.Queries.Results;
using Bustan.Application.Features.ProductImages.Queries.Results;
using Bustan.Application.Features.Reviews.Queries.Results;
using Bustan.Application.Features.Suppliers.Queries.Results;

namespace Bustan.Application.Features.Products.Queries.Results
{
    public class ProductDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string Description { get; set; }

        public int InStock { get; set; }
        public int SoldQuantity { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public decimal OriginalPrice { get; set; }     
        public decimal? DiscountAmount { get; set; }   
        public int? DiscountPercent { get; set; }     
        public decimal FinalPrice { get; set; }

        public bool HasActiveOffer { get; set; }
        public string OfferSource { get; set; } // Product / Category / Global / None
        public DateTime? OfferEndDate { get; set; }

        public List<ProductImageDto> Images { get; set; } = new();

        public SupplierDto Supplier { get; set; }
        public CategoryDto Category { get; set; }
        public ReviewPublicDto Review { get; set; }
        public double AverageRating { get; set; }
        public int ReviewsCount { get; set; }
    }
}
