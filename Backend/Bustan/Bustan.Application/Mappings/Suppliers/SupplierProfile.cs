using AutoMapper;

namespace Bustan.Application.Mappings.Suppliers
{
    public partial class SupplierProfile : Profile
    {
        public SupplierProfile()
        {
            GetSupplierByIdMapping();
            AddSupplierMapping();
            UpdateSupplierMapping();
        }
    }
}
