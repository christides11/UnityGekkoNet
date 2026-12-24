using System.Runtime.InteropServices;

namespace UnityGekkoNet.Native
{
    [StructLayout(LayoutKind.Sequential)]
    public struct GekkoConfig
    {
        public byte num_players;
        public byte max_spectators;
        public byte max_input_prediction_window;
        public uint spectator_delay;
        public uint input_size;
        public uint state_size;
        public byte limited_saving;
        public byte desync_detection;
        public uint check_distance;
    }
}