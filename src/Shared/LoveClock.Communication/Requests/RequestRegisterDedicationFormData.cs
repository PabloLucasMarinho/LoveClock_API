using Microsoft.AspNetCore.Http;

namespace LoveClock.Communication.Requests
{
    public class RequestRegisterDedicationFormData : RequestDedicationJson
    {
        public IFormFile? Image { get; set; }
    }
}
