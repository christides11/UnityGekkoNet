using System.Runtime.InteropServices;

namespace UnityGekkoNet.Native
{
    [StructLayout(LayoutKind.Sequential)]
    public struct GekkoRollbackStats
    {
        public uint total_count;
        public uint last_frames;
        public float avg_frames;
        public uint max_frames;
        public uint total_stalls;
    }
}