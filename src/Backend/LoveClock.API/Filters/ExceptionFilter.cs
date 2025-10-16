using LoveClock.Exceptions.ExceptionsBase;
using LoveClock.Communication.Responses;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using LoveClock.Exceptions;

namespace LoveClock.API.Filters
{
    public class ExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is LoveClockException loveClockException)
                HandleProjectException(loveClockException, context);
            else
                HandleUnknownException(context);
        }

        private static void HandleProjectException(LoveClockException loveClockException, ExceptionContext context)
        {
                context.HttpContext.Response.StatusCode = (int)loveClockException.GetStatusCode();
                context.Result = new ObjectResult(new ResponseErrorJson(loveClockException.GetErrorMessages()));
        }

        private static void HandleUnknownException(ExceptionContext context)
        {
            context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Result = new ObjectResult(new ResponseErrorJson(ResourceMessagesException.UNKNOWN_ERROR));
        }
    }
}
