using AutoMapper;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;

        public SupplierService(IUnitOfWorkRepository unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }
        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.SupplierRepository
                .IsExistByIdAsync(id);
        }

        public Task<bool> IsNameExistAsync(string name, string? id = null)
        {
            if(id is not null)
            {
                return _unit.SupplierRepository
                    .IsExistAsync(s => s.Name.Contains(name) && s.Id != id);
            }
            return _unit.SupplierRepository
                .IsExistAsync(s => s.Name.Contains(name));
        }
    }
}
