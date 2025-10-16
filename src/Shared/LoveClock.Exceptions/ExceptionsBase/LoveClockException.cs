using System.Net;

namespace LoveClock.Exceptions.ExceptionsBase
{
    public abstract class LoveClockException : SystemException
    {
        protected LoveClockException(string message) : base(message) { }

        public abstract IList<string> GetErrorMessages();
        public abstract HttpStatusCode GetStatusCode();
    }
}
