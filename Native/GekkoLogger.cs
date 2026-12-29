using System;
using System.Runtime.InteropServices;
using AOT;

using UnityEngine;

namespace UnityGekkoNet.Native
{
    public static unsafe class GekkoLogger
    {
        private static readonly GekkoLogCallback Callback = LogMessage;

        public static void Enable()
        {
            GekkoNative.gekko_set_log_callback(Callback);
        }

        public static void Disable()
        {
            GekkoNative.gekko_set_log_callback(null);
        }

        [MonoPInvokeCallback(typeof(GekkoLogCallback))]
        private static void LogMessage(GekkoLogLevel level, byte* message)
        {
            string text = Marshal.PtrToStringUTF8((IntPtr)message);
            switch (level)
            {
                case GekkoLogLevel.GekkoLogError:
                    Debug.LogError(text);
                    break;
                case GekkoLogLevel.GekkoLogWarning:
                    Debug.LogWarning(text);
                    break;
                case GekkoLogLevel.GekkoLogInfo:
                    Debug.Log(text);
                    break;
            }
        }
    }
}