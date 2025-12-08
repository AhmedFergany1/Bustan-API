using Bustan.Application.Interfaces.IRepositories;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Contexts;
using Bustan.Infrastructure.Implementations.Repositories.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Bustan.Infrastructure.Implementations.Repositories
{
    public class OrderRepository : GenericRepository<Order> , IOrderRepository
    {
        private readonly BustanDbContext _context;
        public OrderRepository(BustanDbContext context): base(context)
        {
            _context = context;
        }

        public async Task<Order?> FirstOrDefaultAsync(
            Expression<Func<Order, bool>> criteria)
        {
            return await _context.Orders
                .Include(o => o.AppUser)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(criteria);
        }
    }
}
