using LoveClock.Application.UseCases.Token.RefreshToken;
using LoveClock.Communication.Requests;
using LoveClock.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace LoveClock.API.Controllers
{
    public class TokenController : LoveClockBaseController
    {
        [HttpPost("refresh-token")]
        [ProducesResponseType(typeof(ResponseTokensJson), StatusCodes.Status200OK)]
        public async Task<IActionResult> RefreshToken(
            [FromServices] IUseRefreshTokenUseCase useCase,
            [FromBody] RequestNewTokenJson request)
        {
            var response = await useCase.Execute(request);

            return Ok(response);
        }
    }
}
