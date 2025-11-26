using AutoMapper;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Features.Categories.Commands.Models;
using Bustan.Application.Features.Categories.Queries.Results;
using Bustan.Application.Features.Suppliers.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWorkRepository unit, IMapper mapper) 
        {
            _unit = unit;
            _mapper = mapper;
        }
        public async Task<bool> IsNameExistAsync(string name, string? id = null)
        {
            if (id is not null)
            {
                return await _unit.CategoryRepository
                .IsExistAsync(c => c.Name.Contains(name) && c.Id != id);
            }
            return await _unit.CategoryRepository
                .IsExistAsync(c => c.Name.Contains(name));
        }
        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.CategoryRepository
                .IsExistByIdAsync(id);
        }

        public async Task<CategoryDto> GetByIdAsync(string id)
        {
            var category = await _unit.CategoryRepository
                .GetByIdAsync(id) ?? throw new NotFoundException("Category", id);

            var categoryDto = _mapper.Map<CategoryDto>(category);
            return categoryDto;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var categories = await _unit.CategoryRepository
                .GetAllAsync();

            var categoryDtos = _mapper.Map<IEnumerable<CategoryDto>>(categories);
            return categoryDtos.OrderBy(c => c.Name);
        }

        public async Task<string> AddCategoryAsync(AddCategoryCommand categoryCommand)
        {
            var category = _mapper.Map<Category>(categoryCommand);

            await _unit.CategoryRepository.AddAsync(category);
            await _unit.CompleteAsync();

            return category.Id;
        }

        public async Task UpdateCategoryAsync(UpdateCategoryCommand categoryCommand)
        {
            var category = await _unit.CategoryRepository
                .GetByIdAsync(categoryCommand.Id) ?? 
                throw new NotFoundException("Category", categoryCommand.Id);

            _mapper.Map(categoryCommand, category);

            _unit.CategoryRepository.Update(category);
            await _unit.CompleteAsync();
        }

        public async Task DeleteCategoryAsync(string id)
        {
            var category = await _unit.CategoryRepository
                .GetByIdAsync(id) ?? 
                throw new NotFoundException("Category", id);

            _unit.CategoryRepository.Delete(category);
            await _unit.CompleteAsync();
        }
        public void Dispose()
        {
            _unit.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
