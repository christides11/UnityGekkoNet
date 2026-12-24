using System.Runtime.InteropServices;

namespace UnityGekkoNet.Native
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct GekkoNetResult
    {
        public GekkoNetAddress addr;
        public uint data_len;
        public void* data;
    }
}