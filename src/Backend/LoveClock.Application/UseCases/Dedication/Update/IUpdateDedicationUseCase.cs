using LoveClock.Communication.Requests;

namespace LoveClock.Application.UseCases.Dedication.Update
{
    public interface IUpdateDedicationUseCase
    {
        public Task Execute(RequestDedicationJson request);
    }
}
