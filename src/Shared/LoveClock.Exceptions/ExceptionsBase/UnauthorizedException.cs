using System.Net;

namespace LoveClock.Exceptions.ExceptionsBase
{
    public class UnauthorizedException : LoveClockException
    {
        public UnauthorizedException(string message) : base(message) { }

        public override IList<string> GetErrorMessages() => [Message];

        public override HttpStatusCode GetStatusCode() => HttpStatusCode.Unauthorized;
    }
}
