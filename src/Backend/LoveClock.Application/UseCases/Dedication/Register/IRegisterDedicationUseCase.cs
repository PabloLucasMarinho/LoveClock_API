using LoveClock.Communication.Requests;
using LoveClock.Communication.Responses;

namespace LoveClock.Application.UseCases.Dedication.Register
{
    public interface IRegisterDedicationUseCase
    {
        public Task<ResponseRegisteredDedicationJson> Execute(RequestRegisterDedicationFormData request);
    }
}
