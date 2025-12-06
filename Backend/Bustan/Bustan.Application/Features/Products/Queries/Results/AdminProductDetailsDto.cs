using Bustan.Application.Features.Reviews.Queries.Results;
using Bustan.Application.Features.Suppliers.Queries.Results;

namespace Bustan.Application.Features.Products.Queries.Results
{
    public class AdminProductDetailsDto : BaseProductDetailsDto
    {
        public int SoldQuantity { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public SupplierDto Supplier { get; set; }
        public List<ReviewAdminDetailsDto> Reviews { get; set; } = new();
    }

}
