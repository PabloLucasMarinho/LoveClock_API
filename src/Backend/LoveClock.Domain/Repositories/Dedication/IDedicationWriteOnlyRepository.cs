namespace LoveClock.Domain.Repositories.Dedication
{
    public interface IDedicationWriteOnlyRepository
    {
        Task Add(Entities.Dedication dedication);
        Task Delete(long dedicationId);
    }
}
