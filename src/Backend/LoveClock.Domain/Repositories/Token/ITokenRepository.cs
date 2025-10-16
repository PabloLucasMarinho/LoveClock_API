namespace LoveClock.Domain.Repositories.Token
{
    public interface ITokenRepository
    {
        public Task<Entities.RefreshToken?> Get(string refreshToken);
        public Task SaveNewRefreshToken(Entities.RefreshToken refreshToken);
    }
}
