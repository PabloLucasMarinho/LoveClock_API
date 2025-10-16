using LoveClock.Domain.Repositories.Dedication;
using Microsoft.EntityFrameworkCore;
using LoveClock.Domain.Entities;

namespace LoveClock.Infrastructure.DataAccess.Repositories
{
    public sealed class DedicationRepository : IDedicationWriteOnlyRepository, IDedicationReadOnlyRepository, IDedicationUpdateOnlyRepository
    {
        private readonly LoveClockDbContext _dbContext;

        public DedicationRepository(LoveClockDbContext dbContext) => _dbContext = dbContext;

        public async Task Add(Dedication dedication) => await _dbContext.Dedication.AddAsync(dedication);

        public async Task Delete(long dedicationId)
        {
            var dedication = await _dbContext.Dedication.FindAsync(dedicationId);

            _dbContext.Dedication.Remove(dedication!);
        }

        async Task<Dedication?> IDedicationReadOnlyRepository.GetDedication(User user)
        {
            return await _dbContext
                .Dedication
                .AsNoTracking()
                .FirstOrDefaultAsync(dedication => dedication.Active && dedication.UserId == user.Id);
        }

        async Task<Dedication?> IDedicationUpdateOnlyRepository.GetDedication(User user)
        {
            return await _dbContext
                .Dedication
                .FirstOrDefaultAsync(dedication => dedication.Active && dedication.UserId == user.Id);
        }

        public void Update(Dedication dedication) => _dbContext.Dedication.Update(dedication);

        public async Task<bool> ExistDedication(User user) =>
            await _dbContext.Dedication.AnyAsync(dedication => dedication.UserId.Equals(user.Id) && user.Active);
    }
}
