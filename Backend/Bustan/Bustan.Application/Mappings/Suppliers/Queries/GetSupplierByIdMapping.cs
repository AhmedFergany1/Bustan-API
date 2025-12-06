using Bustan.Application.Features.Suppliers.Queries.Results;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.Suppliers
{
    public partial class SupplierProfile
    {
        private void GetSupplierByIdMapping() 
        {
            CreateMap<Supplier, SupplierDto>()
                .ForMember(dest => dest.SupplierId,
                    opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ProductsCount,
                    opt => opt.MapFrom(src => src.Products.Count.ToString()));
        }
    }
}
