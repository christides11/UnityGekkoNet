using System.Runtime.InteropServices;

namespace UnityGekkoNet.Native
{
    [StructLayout(LayoutKind.Sequential)]
    public struct GekkoNetworkStats
    {
        public float kb_sent;
        public float kb_received;
        public ushort last_ping;
        public float avg_ping;
        public float jitter;
    }
}