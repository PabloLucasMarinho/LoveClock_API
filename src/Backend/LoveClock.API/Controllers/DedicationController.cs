using LoveClock.Application.UseCases.Dedication.Register;
using LoveClock.Application.UseCases.Dedication.GetById;
using LoveClock.Application.UseCases.Dedication.Delete;
using LoveClock.Application.UseCases.Dedication.Update;
using LoveClock.Communication.Responses;
using LoveClock.Communication.Requests;
using LoveClock.API.Attributes;
using Microsoft.AspNetCore.Mvc;
using LoveClock.Application.UseCases.Dedication.Image;

namespace LoveClock.API.Controllers
{
    [AuthenticatedUser]
    public class DedicationController : LoveClockBaseController
    {
        [HttpPost]
        [ProducesResponseType(typeof(ResponseRegisteredDedicationJson), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register(
            [FromServices] IRegisterDedicationUseCase useCase,
            [FromForm] RequestRegisterDedicationFormData request)
        {
            var response = await useCase.Execute(request);

            return Created(string.Empty, response);
        }

        [HttpGet]
        [ProducesResponseType(typeof(ResponseDedicationJson), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDedication(
            [FromServices] IGetDedicationUseCase useCase)
        {
            var response = await useCase.Execute();

            if (response is not null)
                return Ok(response);

            return NoContent();
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            [FromServices] IDeleteDedicationUseCase useCase)
        {
            await useCase.Execute();

            return NoContent();
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            [FromServices] IUpdateDedicationUseCase useCase,
            [FromBody] RequestDedicationJson request)
        {
            await useCase.Execute(request);

            return NoContent();
        }

        [HttpPut]
        [Route("image")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateImage(
            [FromServices] IUpdateImageDedicationUseCase useCase,
            IFormFile file)
        {
            await useCase.Execute(file);

            return NoContent();
        }
    }
}
