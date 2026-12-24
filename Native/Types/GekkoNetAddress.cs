using System.Runtime.InteropServices;

namespace UnityGekkoNet.Native
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct GekkoNetAddress
    {
        public void* data;
        public uint size;
    }
}