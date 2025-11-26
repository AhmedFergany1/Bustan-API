using Bustan.Application.Features.Suppliers.Queries.Results;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.Suppliers
{
    public partial class SupplierProfile
    {
        public void GetSupplierByIdMapping() 
        {
            CreateMap<Supplier, SupplierDto>();
        }
    }
}
