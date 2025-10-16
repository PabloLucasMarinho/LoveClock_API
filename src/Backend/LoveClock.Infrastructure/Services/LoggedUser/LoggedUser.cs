using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using LoveClock.Domain.Entities;
using LoveClock.Domain.Security.Tokens;
using LoveClock.Domain.Services.LoggedUser;
using LoveClock.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace LoveClock.Infrastructure.Services.LoggedUser
{
    public class LoggedUser : ILoggedUser
    {
        private readonly LoveClockDbContext _dbContext;
        private readonly ITokenProvider _tokenProvider;

        public LoggedUser(LoveClockDbContext dbContext, ITokenProvider tokenProvider)
        {
            _dbContext = dbContext;
            _tokenProvider = tokenProvider;
        }

        public async Task<User> User()
        {
            var token = _tokenProvider.Value();

            var tokenHandler = new JwtSecurityTokenHandler();

            var jwtSecurityToken = tokenHandler.ReadJwtToken(token);

            var identifier = jwtSecurityToken.Claims.First(claim => claim.Type == ClaimTypes.Sid).Value;

            var userIdentifier = Guid.Parse(identifier);

            return await _dbContext.Users.AsNoTracking().FirstAsync(user => user.Active && user.UserIdentifier == userIdentifier);
        }
    }
}
