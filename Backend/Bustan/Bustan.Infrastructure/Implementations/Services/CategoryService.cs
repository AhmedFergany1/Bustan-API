using AutoMapper;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;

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
    }
}
