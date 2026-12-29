using System;

namespace UnityGekkoNet.Runtime
{
    public static class GeneralHelpers
    {
        public static long NowInMilliseconds()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }
    }
}