using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Categories.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Categories.Commands.Handlers
{
    public class CategoryCommandHandler : ResponseHandler,
        IRequestHandler<AddCategoryCommand, Response<string>>,
        IRequestHandler<UpdateCategoryCommand, Response<string>>,
        IRequestHandler<DeleteCategoryCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public CategoryCommandHandler(
            IUnitOfWorkService unit,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _unit = unit;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(AddCategoryCommand request, CancellationToken cancellationToken)
        {
            var categoryId = await _unit.CategoryService
                .AddCategoryAsync(request);

            return Created(categoryId, _stringLocalizer[SharedResourceKeys.CategoryCreated]);
        }

        public async Task<Response<string>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            await _unit.CategoryService
                .UpdateCategoryAsync(request);

            return Success(request.Id, _stringLocalizer[SharedResourceKeys.CategoryUpdated]);
        }

        public async Task<Response<string>> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            await _unit.CategoryService
                .DeleteCategoryAsync(request.Id);

            return Deleted<string>(_stringLocalizer[SharedResourceKeys.CategoryDeleted]);
        }
    }
}
