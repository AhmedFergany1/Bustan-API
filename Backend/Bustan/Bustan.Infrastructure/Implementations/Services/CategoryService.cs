using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Categories.Commands.Models;
using Bustan.Application.Features.Categories.Enums;
using Bustan.Application.Features.Categories.Queries.Models;
using Bustan.Application.Features.Categories.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Persistence.Extensions;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;

        public CategoryService(
            IUnitOfWorkRepository unit,
            IMapper mapper, IFileService fileService) 
        {
            _unit = unit;
            _mapper = mapper;
            _fileService = fileService;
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

        public async Task<PaginatedResult<CategoryDto>> GetCategoriesWithPaginated(
            GetCategoryListPaginatedQuery query)
        {
            var term = query.SearchTerm?.Trim();

            IQueryable<Category> queryableCategories = _unit.CategoryRepository
                .FindAllAsQuarable(c =>
                (
                    string.IsNullOrWhiteSpace(term) ||
                    c.Name.Contains(term)
                ), ["Products"]);

            queryableCategories = (query.OrderField)
               switch
            {
                CategorySortField.ProductCount => query.OrderBy == SortDirection.Asc ?
                    queryableCategories.OrderBy(s => s.Products.Count) :
                    queryableCategories.OrderByDescending(s => s.Products.Count),

                CategorySortField.Name => query.OrderBy == SortDirection.Asc ?
                    queryableCategories.OrderBy(s => s.Name) :
                    queryableCategories.OrderByDescending(s => s.Name),

                CategorySortField.CreatedAt => query.OrderBy == SortDirection.Asc ?
                    queryableCategories.OrderBy(s => s.CreatedAt) :
                    queryableCategories.OrderByDescending(s => s.CreatedAt),
               
                _ => queryableCategories.OrderByDescending(c => c.Products.Count),
            };

            var paginated = await queryableCategories
                   .ProjectTo<CategoryDto>(_mapper.ConfigurationProvider)
                   .ToPaginatedListAsync(query.PageNumber, query.PageSize);

            return paginated;
        }

        public async Task<string> AddCategoryAsync(AddCategoryCommand categoryCommand)
        {
            var category = new Category
            {
                Name =  categoryCommand.Name,
                ImageUrl =  await _fileService
                    .UploadFileAsync(categoryCommand.File, "categories")
            };

            await _unit.CategoryRepository.AddAsync(category);
            await _unit.CompleteAsync();

            return category.Id;
        }

        public async Task UpdateCategoryAsync(UpdateCategoryCommand categoryCommand)
        {
            var category = await _unit.CategoryRepository
                .GetByIdAsync(categoryCommand.Id) ?? 
                throw new NotFoundException("Category", categoryCommand.Id);

            var newImageUrl = await _fileService.UpdateFileAsync(
                categoryCommand.File,
                "categories",
                category.ImageUrl);

            category.Name = categoryCommand.Name;
            category.ImageUrl = newImageUrl;

            _unit.CategoryRepository.Update(category);
            await _unit.CompleteAsync();
        }

        public async Task DeleteCategoryAsync(string id)
        {
            var category = await _unit.CategoryRepository
                .GetByIdAsync(id) ?? 
                throw new NotFoundException("Category", id);

            _fileService.DeleteFileUrl(category.ImageUrl);

            _unit.CategoryRepository.Delete(category);
            await _unit.CompleteAsync();
        }
        public async Task SoftDeleteCategoryAsync(string id)
        {
            var category = await _unit.CategoryRepository
                .GetByIdAsync(id) ?? 
                throw new NotFoundException("Category", id);

            //_fileService.DeleteFileUrl(category.ImageUrl);
            category.IsDeleted = true;

            _unit.CategoryRepository.Update(category);
            await _unit.CompleteAsync();
        }
        
        
        public async Task<string> UpdateCategoryNameAsync(
            UpdateCategoryNameCommand command)
        {
            var category = await _unit.CategoryRepository
                .FindAsync(c => c.Id == command.CategoryId) ??
                throw new NotFoundException("Category", command.CategoryId);

            category.Name = command.CategoryName;

            _unit.CategoryRepository.Update(category);
            await _unit.CompleteAsync();

            return category.Id;
        }
        
        
        public void Dispose()
        {
            _unit.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
