

namespace Bustan.Application.Features.Suppliers.Queries.Results
{
    public class SupplierDto
    {
        public string SupplierId { get; set; }
        public string Name { get; set; }
        public string? Notes { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string? Email { get; set; }
        public string ProductsCount { get; set; }
    }
}
