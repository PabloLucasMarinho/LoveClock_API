namespace LoveClock.Domain.Repositories.Dedication
{
    public interface IDedicationReadOnlyRepository
    {
        public Task<Entities.Dedication?> GetDedication(Entities.User user);
        public Task<bool> ExistDedication(Entities.User user);
    }
}
