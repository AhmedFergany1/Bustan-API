using Bustan.Application.Features.Suppliers.Commands.Models;
using Bustan.Application.Features.Suppliers.Queries.Results;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.Suppliers
{
    public partial class SupplierProfile
    {
        private void AddSupplierMapping()
        {
            CreateMap<AddSupplierCommand, Supplier>();
        }
    }
}
