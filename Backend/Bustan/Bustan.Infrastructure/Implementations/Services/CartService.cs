using AutoMapper;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;

        public CartService(IUnitOfWorkRepository unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.CartRepository
                .IsExistByIdAsync(id);
        }
    }
}
