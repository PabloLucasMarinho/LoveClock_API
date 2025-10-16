using Microsoft.AspNetCore.Http;

namespace LoveClock.Application.UseCases.Dedication.Image
{
    public interface IUpdateImageDedicationUseCase
    {
        public Task Execute(IFormFile file);
    }
}
