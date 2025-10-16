using System.Net;

namespace LoveClock.Exceptions.ExceptionsBase
{
    public class RefreshTokenNotFoundException : LoveClockException
    {
        public RefreshTokenNotFoundException() : base(ResourceMessagesException.EXPIRED_SESSION) { }

        public override IList<string> GetErrorMessages() => [Message];

        public override HttpStatusCode GetStatusCode() => HttpStatusCode.Unauthorized;
    }
}
