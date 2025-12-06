using Bustan.Application.Features.Products.Queries.Results;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.Products
{
    public partial class ProductProfile
    {
        private void GetPublicProductPaginatedMapping()
        {
            CreateMap<Product, UserProductListDto>()
                .ForMember(
                    dest => dest.ProductId,
                    opt => opt.MapFrom(src => src.Id))
                .ForMember(
                    dest => dest.OriginalPrice,
                    opt => opt.MapFrom(src => src.SellingPrice))
                .ForMember(
                    dest => dest.MainImageUrl,
                    opt => opt.MapFrom(src => src.Images
                           .Where(i => i.IsPrimary)
                           .Select(i => i.ImageUrl)
                           .FirstOrDefault()));
        }
    }
}
