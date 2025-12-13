using Bustan.Application.Interfaces.IRepositories;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Contexts;
using Bustan.Infrastructure.Implementations.Repositories.Generic;


namespace Bustan.Infrastructure.Implementations.Repositories
{
    public class RagCollectionRepository 
        : GenericRepository<RagCollection> , IRagCollectionRepository
    {
        private readonly BustanDbContext _context;
        public RagCollectionRepository(BustanDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
