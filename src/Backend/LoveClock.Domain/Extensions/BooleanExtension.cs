using System.Runtime.CompilerServices;

namespace LoveClock.Domain.Extensions
{
    public static class BooleanExtension
    {
        public static bool IsFalse(this bool value) => !value;
    }
}
