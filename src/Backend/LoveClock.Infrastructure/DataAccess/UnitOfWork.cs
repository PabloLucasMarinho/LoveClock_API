using LoveClock.Domain.Repositories;

namespace LoveClock.Infrastructure.DataAccess
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly LoveClockDbContext _dbContext;

        public UnitOfWork(LoveClockDbContext dbContext) => _dbContext = dbContext;

        public async Task Commit() => await _dbContext.SaveChangesAsync();
    }
}
