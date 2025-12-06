using Bustan.Application.Features.Products.Queries.Results;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.Products
{
    public partial class ProductProfile
    {
        private void GetProductByIdMapping()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(
                    dest => dest.OriginalPrice,
                    opt => opt.MapFrom(src => src.SellingPrice));
        }
    }
}
