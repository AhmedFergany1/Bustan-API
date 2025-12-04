using Bustan.Application.Interfaces.IRepositories.Generic;
using Bustan.Domain.Entities;
using System.Linq.Expressions;

namespace Bustan.Application.Interfaces.IRepositories
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<Order?> FirstOrDefaultAsync(Expression<Func<Order, bool>> criteria);
    }
}
