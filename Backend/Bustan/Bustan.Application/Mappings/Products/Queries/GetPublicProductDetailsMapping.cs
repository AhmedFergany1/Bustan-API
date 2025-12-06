using Bustan.Application.Features.Products.Queries.Results;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.Products
{
    public partial class ProductProfile
    {
        private void GetPublicProductDetailsMapping()
        {
            CreateMap<Product, UserProductDetailsDto>()
                .ForMember(
                    dest => dest.ProductId,
                    opt => opt.MapFrom(src => src.Id))
                .ForMember(
                    dest => dest.OriginalPrice,
                    opt => opt.MapFrom(src => src.SellingPrice));
        }
    }
}

