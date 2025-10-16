using LoveClock.Application.UseCases.Login.DoLogin;
using LoveClock.Communication.Responses;
using LoveClock.Communication.Requests;
using Microsoft.AspNetCore.Mvc;

namespace LoveClock.API.Controllers
{
    public class LoginController : LoveClockBaseController
    {
        [HttpPost]
        [ProducesResponseType(typeof(ResponseRegisteredUserJson), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(
            [FromServices] IDoLoginUseCase useCase,
            [FromBody] RequestLoginJson request)
        {
            var response = await useCase.Execute(request);

            return Ok(response);
        }
    }
}
