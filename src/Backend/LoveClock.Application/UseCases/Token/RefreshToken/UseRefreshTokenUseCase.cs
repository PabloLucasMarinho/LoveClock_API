using LoveClock.Communication.Requests;
using LoveClock.Communication.Responses;
using LoveClock.Domain.Repositories;
using LoveClock.Domain.Repositories.Token;
using LoveClock.Domain.Security.Tokens;
using LoveClock.Domain.ValueObjects;
using LoveClock.Exceptions.ExceptionsBase;

namespace LoveClock.Application.UseCases.Token.RefreshToken
{
    public class UseRefreshTokenUseCase : IUseRefreshTokenUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenRepository _repository;
        private readonly IRefreshTokenGenerator _refreshTokenGenerator;
        private readonly IAccessTokenGenerator _accessTokenGenerator;

        public UseRefreshTokenUseCase(
            IUnitOfWork unitOfWork,
            ITokenRepository repository,
            IRefreshTokenGenerator refreshTokenGenerator,
            IAccessTokenGenerator accessTokenGenerator)
        {
            _unitOfWork = unitOfWork;
            _repository = repository;
            _refreshTokenGenerator = refreshTokenGenerator;
            _accessTokenGenerator = accessTokenGenerator;
        }

        public async Task<ResponseTokensJson> Execute(RequestNewTokenJson request)
        {
            var refreshToken = await _repository.Get(request.RefreshToken);

            if (refreshToken is null)
                throw new RefreshTokenNotFoundException();

            var refreshTokenValidUntil = refreshToken.CreatedOn.AddDays(LoveClockRuleConstants.REFRESH_TOKEN_EXPIRATION_DAYS);
            if (DateTime.Compare(refreshTokenValidUntil, DateTime.UtcNow) < 0)
                throw new RefreshTokenExpiredException();

            var newRefreshToken = new Domain.Entities.RefreshToken
            {
                Value = _refreshTokenGenerator.Generate(),
                UserId = refreshToken.UserId,
            };

            await _repository.SaveNewRefreshToken(newRefreshToken);

            await _unitOfWork.Commit();

            return new ResponseTokensJson
            {
                AccessToken = _accessTokenGenerator.Generate(refreshToken.User.UserIdentifier),
                RefreshToken = newRefreshToken.Value
            };
        }
    }
}
