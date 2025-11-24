using Bustan.Application.Interfaces.IRepositories;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Contexts;
using Bustan.Infrastructure.Implementations.Repositories.Generic;

namespace Bustan.Infrastructure.Implementations.Repositories
{
    public class OrderRepository : GenericRepository<Order> , IOrderRepository
    {
        private readonly BustanDbContext _context;
        public OrderRepository(BustanDbContext context): base(context)
        {
            _context = context;
        }
    }
}
