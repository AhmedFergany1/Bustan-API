using Bustan.Application.Interfaces.IRepositories;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Contexts;
using Bustan.Infrastructure.Implementations.Repositories.Generic;

namespace Bustan.Infrastructure.Implementations.Repositories
{
    public class AppUserRepository : GenericRepository<AppUser> , IAppUserRepository
    {
        private readonly BustanDbContext _context;
        public AppUserRepository(BustanDbContext context): base(context)
        {
            _context = context;
        }
    }
}
