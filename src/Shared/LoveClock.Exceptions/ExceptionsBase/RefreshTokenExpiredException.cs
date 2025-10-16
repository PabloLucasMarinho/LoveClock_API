using System.Net;

namespace LoveClock.Exceptions.ExceptionsBase
{
    public class RefreshTokenExpiredException : LoveClockException
    {
        public RefreshTokenExpiredException() : base(ResourceMessagesException.INVALID_SESSION) { }

        public override IList<string> GetErrorMessages() => [Message];

        public override HttpStatusCode GetStatusCode() => HttpStatusCode.Forbidden;
    }
}
