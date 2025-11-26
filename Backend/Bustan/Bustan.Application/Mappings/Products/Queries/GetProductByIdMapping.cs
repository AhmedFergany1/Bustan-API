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
                    opt => opt.MapFrom(src => src.SellingPrice))
                .ForMember(
                    dest => dest.Images,
                    opt => opt.MapFrom(src => src.Images.Select(img => img.ImageUrl).ToList()))
                .ForMember(
                    dest => dest.AverageRating,
                    opt => opt.MapFrom(src => src.Reviews.Any() ? src.Reviews.Average(r => r.Rating) : null))
                .ForMember(
                    dest => dest.TotalReviews,
                    opt => opt.MapFrom(src => src.Reviews.Count));
        }
    }
}
