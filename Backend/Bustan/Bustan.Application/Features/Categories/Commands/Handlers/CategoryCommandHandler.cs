using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Categories.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;

namespace Bustan.Application.Features.Categories.Commands.Handlers
{
    public class CategoryCommandHandler : ResponseHandler,
        IRequestHandler<AddCategoryCommand, Response<string>>,
        IRequestHandler<UpdateCategoryCommand, Response<string>>,
        IRequestHandler<DeleteCategoryCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;

        public CategoryCommandHandler(IUnitOfWorkService unit)
        {
            _unit = unit;
        }
        public async Task<Response<string>> Handle(AddCategoryCommand request, CancellationToken cancellationToken)
        {
            var categoryId = await _unit.CategoryService
                .AddCategoryAsync(request);

            return Created(categoryId, "Category Created Successfully");
        }

        public async Task<Response<string>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            await _unit.CategoryService
                .UpdateCategoryAsync(request);

            return Success(request.Id, "Category Updated Successfully");
        }

        public async Task<Response<string>> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            await _unit.CategoryService
                .DeleteCategoryAsync(request.Id);

            return Deleted<string>("Category Deleted Successfully");
        }
    }
}
