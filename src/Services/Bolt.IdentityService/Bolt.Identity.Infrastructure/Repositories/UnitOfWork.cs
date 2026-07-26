using Bolt.Identity.Application.Interfaces;
using Bolt.Identity.Infrastructure.Persistence;

namespace Bolt.Identity.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IdentityDbContext _dbContext;

        public UnitOfWork(IdentityDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<int> SaveChangesAsync() => _dbContext.SaveChangesAsync();
    }
}
