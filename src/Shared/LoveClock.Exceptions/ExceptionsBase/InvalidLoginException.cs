using System.Net;

namespace LoveClock.Exceptions.ExceptionsBase
{
    public class InvalidLoginException : LoveClockException
    {
        public InvalidLoginException() : base(ResourceMessagesException.INVALID_EMAIL_OR_PASSWORD) { }

        public override IList<string> GetErrorMessages() => [Message];

        public override HttpStatusCode GetStatusCode() => HttpStatusCode.Unauthorized;
    }
}
