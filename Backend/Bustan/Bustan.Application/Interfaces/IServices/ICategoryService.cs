
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Categories.Commands.Models;
using Bustan.Application.Features.Categories.Queries.Models;
using Bustan.Application.Features.Categories.Queries.Results;
using Bustan.Domain.Entities;
using MediatR;

namespace Bustan.Application.Interfaces.IServices
{
    public interface ICategoryService
    {
        Task<bool> IsNameExistAsync(string name, string? id = null);
        Task<bool> IsExistAsync(string id);
        Task<CategoryDto> GetByIdAsync(string id);
        Task<IEnumerable<CategoryDto>> GetAllAsync();
        Task<PaginatedResult<CategoryDto>> GetCategoriesWithPaginated(
            GetCategoryListPaginatedQuery query);
        Task<string> AddCategoryAsync(AddCategoryCommand categoryDto);
        Task UpdateCategoryAsync(UpdateCategoryCommand categoryDto);
        Task DeleteCategoryAsync(string id);
        Task SoftDeleteCategoryAsync(string id);
        Task<string> UpdateCategoryNameAsync(
            UpdateCategoryNameCommand command);
    }
}
