using LoveClock.Communication.Requests;
using LoveClock.Communication.Responses;

namespace LoveClock.Application.UseCases.User.Register
{
    public interface IRegisterUserUseCase
    {
        public Task<ResponseRegisteredUserJson> Execute(RequestRegisterUserJson request);
    }
}
