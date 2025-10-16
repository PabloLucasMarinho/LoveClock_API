using LoveClock.Communication.Responses;

namespace LoveClock.Application.UseCases.Dedication.GetById
{
    public interface IGetDedicationUseCase
    {
        public Task<ResponseDedicationJson> Execute();
    }
}
