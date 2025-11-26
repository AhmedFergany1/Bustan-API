using AutoMapper;

namespace Bustan.Application.Mappings.Categories
{
    public partial class CategoryProfile : Profile
    {
        public CategoryProfile()
        {
            GetCategoryByIdMapping();
            AddCategoryMapping();
            UpdateCategoryMapping();
        }
    }
}
