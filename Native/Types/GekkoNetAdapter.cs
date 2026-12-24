using System;
using System.Runtime.InteropServices;

namespace UnityGekkoNet.Native
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct GekkoNetAdapter
    {
        public IntPtr send_data;
        public IntPtr receive_data;
        public IntPtr free_data;
    }
}