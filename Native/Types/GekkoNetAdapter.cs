using System;
using System.Runtime.InteropServices;

namespace UnityGekkoNet.Native
{
    [StructLayout(LayoutKind.Sequential)]
    public struct GekkoNetAdapter
    {
        public IntPtr sendData;
        public IntPtr receiveData;
        public IntPtr freeData;
    }
}