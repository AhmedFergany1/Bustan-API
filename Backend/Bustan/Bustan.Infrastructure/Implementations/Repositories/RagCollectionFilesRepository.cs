using Bustan.Application.Interfaces.IRepositories;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Contexts;
using Bustan.Infrastructure.Implementations.Repositories.Generic;


namespace Bustan.Infrastructure.Implementations.Repositories
{
    public class RagCollectionFilesRepository 
        : GenericRepository<RagCollectionFile> , IRagCollectionFilesRepository
    {
        private readonly BustanDbContext _context;
        public RagCollectionFilesRepository(BustanDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
