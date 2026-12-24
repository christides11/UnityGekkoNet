using System.Runtime.InteropServices;

namespace UnityGekkoNet.Native
{
    [StructLayout(LayoutKind.Sequential)]
    public struct GekkoSessionEvent
    {
        public GekkoSessionEventType type;
        public GekkoSessionEventData data;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct GekkoSessionEventData
    {
        [FieldOffset(0)] public GekkoSyncing syncing;
        [FieldOffset(0)] public GekkoConnected connected;
        [FieldOffset(0)] public GekkoDisconnected disconnected;
        [FieldOffset(0)] public GekkoDesynced desynced;
        [FieldOffset(0)] public GekkoReplayDesynced replayDesynced;
        
        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct GekkoSyncing
        {
            public int handle;
            public byte current;
            public byte max;
        }
        
        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct GekkoConnected
        {
            public int handle;
        }
        
        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct GekkoDisconnected
        {
            public int handle;
        }
        
        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct GekkoDesynced
        {
            public int frame;
            public uint local_checksum;
            public uint remote_checksum;
            public int remote_handle;
        }
        
        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct GekkoReplayDesynced
        {
            public int frame;
            public uint checksum;
            public uint recorded_checksum;
        }
    }
}