
using Bustan.Application.Features.Categories.Queries.Results;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.Categories
{
    public partial class CategoryProfile
    {
        public void GetCategoryByIdMapping()
        {
            CreateMap<Category, CategoryDto>()
                .ForMember(
                    dest => dest.ProductCount,
                    opt => opt.MapFrom(src => src.Products.Count));
        }
    }
}
