using LoveClock.Communication.Requests;
using LoveClock.Communication.Responses;

namespace LoveClock.Application.UseCases.Login.DoLogin
{
    public interface IDoLoginUseCase
    {
        public Task<ResponseRegisteredUserJson> Execute(RequestLoginJson request);
    }
}
