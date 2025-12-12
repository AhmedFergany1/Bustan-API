using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Categories.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Categories.Commands.Handlers
{
    public class CategoryCommandHandler : ResponseHandler,
        IRequestHandler<AddCategoryCommand, Response<string>>,
        IRequestHandler<UpdateCategoryCommand, Response<string>>,
        IRequestHandler<DeleteCategoryCommand, Response<string>>,
        IRequestHandler<SoftDeleteCategoryCommand, Response<string>>,
        IRequestHandler<UpdateCategoryNameCommand, Response<string>>
    {
        private readonly ICategoryService _categoryService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public CategoryCommandHandler(
            ICategoryService categoryService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _categoryService = categoryService;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(
            AddCategoryCommand request, CancellationToken cancellationToken)
        {
            var categoryId = await _categoryService
                .AddCategoryAsync(request);

            return Created(categoryId, _stringLocalizer
                [SharedResourceKeys.CategoryCreated]);
        }

        public async Task<Response<string>> Handle(
            UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            await _categoryService
                .UpdateCategoryAsync(request);

            return Success(request.Id, _stringLocalizer
                [SharedResourceKeys.CategoryUpdated]);
        }

        public async Task<Response<string>> Handle(
            DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            await _categoryService
                .DeleteCategoryAsync(request.Id);

            return Deleted<string>(_stringLocalizer
                [SharedResourceKeys.CategoryDeleted]);
        }

        public async Task<Response<string>> Handle(
            SoftDeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            await _categoryService
                .SoftDeleteCategoryAsync(request.Id);

            return Deleted<string>(_stringLocalizer
                [SharedResourceKeys.CategoryDeleted]);
        }

        public async Task<Response<string>> Handle(
            UpdateCategoryNameCommand request, CancellationToken cancellationToken)
        {
            var categoryId = await _categoryService
                .UpdateCategoryNameAsync(request);

            return Success(categoryId, _stringLocalizer
               [SharedResourceKeys.CategoryUpdated]);
        }
    }
}
