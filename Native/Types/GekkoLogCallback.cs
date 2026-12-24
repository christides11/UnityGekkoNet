using System.Runtime.InteropServices;

namespace UnityGekkoNet.Native
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate void GekkoLogCallback(GekkoLogLevel level, byte* message);
}