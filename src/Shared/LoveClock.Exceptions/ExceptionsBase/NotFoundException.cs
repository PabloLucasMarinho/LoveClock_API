using System.Net;

namespace LoveClock.Exceptions.ExceptionsBase
{
    public class NotFoundException : LoveClockException
    {
        public NotFoundException(string message) : base(message) { }

        public override IList<string> GetErrorMessages() => [Message];

        public override HttpStatusCode GetStatusCode() => HttpStatusCode.NotFound;
    }
}
