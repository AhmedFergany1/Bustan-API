using Bustan.Application.Features.Categories.Commands.Models;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.Categories
{
    public partial class CategoryProfile
    {
        private void AddCategoryMapping()
        {
            CreateMap<AddCategoryCommand, Category>();
        }
    }
}

