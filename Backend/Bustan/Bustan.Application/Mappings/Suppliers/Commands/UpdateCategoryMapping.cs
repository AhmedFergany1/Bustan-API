using Bustan.Application.Features.Suppliers.Commands.Models;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.Suppliers
{
    public partial class SupplierProfile
    {
        private void UpdateSupplierMapping()
        {
            CreateMap<UpdateSupplierCommand, Supplier>();
        }
    }
}
