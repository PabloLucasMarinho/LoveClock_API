using LoveClock.Domain.Entities;

namespace LoveClock.Domain.Services.LoggedUser
{
    public interface ILoggedUser
    {
        public Task<User> User();
    }
}
