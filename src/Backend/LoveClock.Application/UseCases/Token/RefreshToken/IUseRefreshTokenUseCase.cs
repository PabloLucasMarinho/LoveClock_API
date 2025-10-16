using LoveClock.Communication.Requests;
using LoveClock.Communication.Responses;

namespace LoveClock.Application.UseCases.Token.RefreshToken
{
    public interface IUseRefreshTokenUseCase
    {
        public Task<ResponseTokensJson> Execute(RequestNewTokenJson request);
    }
}
