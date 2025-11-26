
using Bustan.Application.Features.Categories.Queries.Results;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.Categories
{
    public partial class CategoryProfile
    {
        public void GetCategoryByIdMapping()
        {
            CreateMap<Category, CategoryDto>();
        }
    }
}
