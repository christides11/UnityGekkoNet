using System.Runtime.InteropServices;

namespace UnityGekkoNet.Native
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate void GekkoLogCallback(GekkoLogLevel level, byte* message);
    
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate void GekkoSendDataCallback(GekkoNetAddress* addr, byte* data, int length);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate GekkoNetResult** GekkoReceiveDataCallback(int* length);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate void GekkoFreeDataCallback(void* data);
}