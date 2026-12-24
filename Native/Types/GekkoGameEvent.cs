using System.Runtime.InteropServices;

namespace UnityGekkoNet.Native
{
    [StructLayout(LayoutKind.Sequential)]
    public struct GekkoGameEvent
    {
        public GekkoGameEventType type;
        public GekkoGameEventData data;
    }
    
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct GekkoGameEventData
    {
        [FieldOffset(0)] public GekkoAdvance advance;
        [FieldOffset(0)] public GekkoSave save;
        [FieldOffset(0)] public GekkoLoad load;

        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct GekkoAdvance
        {
            public int frame;
            public uint input_len;
            public byte* inputs;
            public byte rolling_back;
            public byte running_ahead;
        }
        
        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct GekkoSave
        {
            public int frame;
            public byte portable;
            public uint* checksum;
            public uint* state_len;
            public byte* state;
        }
        
        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct GekkoLoad
        {
            public int frame;
            public uint stateLength;
            public byte* state;
        }
    }
}