using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Categories.Queries.Models;
using Bustan.Application.Features.Categories.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using MediatR;

namespace Bustan.Application.Features.Categories.Queries.Handlers
{
    public class CategoryQueryHandler : ResponseHandler,
        IRequestHandler<GetCategoryByIdQuery, Response<CategoryDto>>,
        IRequestHandler<GetCategoryListQuery, Response<IEnumerable<CategoryDto>>>,
        IRequestHandler<GetCategoryListPaginatedQuery, PaginatedResult<CategoryDto>>
    {
        private readonly ICategoryService _categoryService;

        public CategoryQueryHandler(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        public async Task<Response<CategoryDto>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var categoryDto = await _categoryService
                .GetByIdAsync(request.Id);

            return Success(categoryDto);
        }

        public async Task<Response<IEnumerable<CategoryDto>>> Handle(GetCategoryListQuery request, CancellationToken cancellationToken)
        {
            var categoryDtos = await _categoryService
                .GetAllAsync();

            return Success(categoryDtos);
        }

        public Task<PaginatedResult<CategoryDto>> Handle(GetCategoryListPaginatedQuery request, CancellationToken cancellationToken)
        {
            var paginatedResult = _categoryService
                .GetCategoriesWithPaginated(request);

            return paginatedResult;
        }
    }
}
