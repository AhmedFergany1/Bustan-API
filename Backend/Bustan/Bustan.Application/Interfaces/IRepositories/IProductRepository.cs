using Bustan.Application.Interfaces.IRepositories.Generic;
using Bustan.Domain.Entities;
using System.Linq.Expressions;

namespace Bustan.Application.Interfaces.IRepositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<List<Product>> GetByIdsAsync(IEnumerable<string> ids);
    }
}
