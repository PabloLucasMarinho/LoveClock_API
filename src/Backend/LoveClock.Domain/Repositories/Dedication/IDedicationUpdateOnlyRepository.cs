namespace LoveClock.Domain.Repositories.Dedication
{
    public interface IDedicationUpdateOnlyRepository
    {
        public Task<Entities.Dedication?> GetDedication(Entities.User user);
        public void Update(Entities.Dedication dedication);
    }
}
