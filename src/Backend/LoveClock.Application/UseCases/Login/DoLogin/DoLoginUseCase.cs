using LoveClock.Communication.Requests;
using LoveClock.Communication.Responses;
using LoveClock.Domain.Extensions;
using LoveClock.Domain.Repositories;
using LoveClock.Domain.Repositories.Token;
using LoveClock.Domain.Repositories.User;
using LoveClock.Domain.Security.Cryptography;
using LoveClock.Domain.Security.Tokens;
using LoveClock.Exceptions.ExceptionsBase;

namespace LoveClock.Application.UseCases.Login.DoLogin
{
    public class DoLoginUseCase : IDoLoginUseCase
    {
        private readonly ITokenRepository _tokenRepository;
        private readonly IAccessTokenGenerator _accessTokenGenerator;
        private readonly IRefreshTokenGenerator _refreshTokenGenerator;
        private readonly IUserReadOnlyRepository _repository;
        private readonly IPasswordEncripter _encripter;
        private readonly IUnitOfWork _unitOfWork;

        public DoLoginUseCase(
            ITokenRepository tokenRepository,
            IAccessTokenGenerator accessTokenGenerator,
            IRefreshTokenGenerator refreshTokenGenerator,
            IUserReadOnlyRepository repository,
            IPasswordEncripter encripter,
            IUnitOfWork unitOfWork)
        {
            _tokenRepository = tokenRepository;
            _accessTokenGenerator = accessTokenGenerator;
            _refreshTokenGenerator = refreshTokenGenerator;
            _repository = repository;
            _encripter = encripter;
            _unitOfWork = unitOfWork;
        }

        public async Task<ResponseRegisteredUserJson> Execute(RequestLoginJson request)
        {
            var user = await _repository.GetByEmail(request.Email);

            if (user is null || _encripter.IsValid(request.Password, user.Password).IsFalse())
                throw new InvalidLoginException();

            var refreshToken = await CreateAndSaveRefreshToken(user);

            return new ResponseRegisteredUserJson
            {
                Name = user.Name,
                Tokens = new ResponseTokensJson
                {
                    AccessToken = _accessTokenGenerator.Generate(user.UserIdentifier),
                    RefreshToken = refreshToken
                }
            };
        }

        private async Task<string> CreateAndSaveRefreshToken(Domain.Entities.User user)
        {
            var refreshToken = new Domain.Entities.RefreshToken
            {
                Value = _refreshTokenGenerator.Generate(),
                UserId = user.Id
            };

            await _tokenRepository.SaveNewRefreshToken(refreshToken);

            await _unitOfWork.Commit();

            return refreshToken.Value;
        }
    }
}
