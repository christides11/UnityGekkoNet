using System;
using System.IO;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Burst;
using UnityEngine;
using Unity.Mathematics;

namespace UnityGekkoNet.Native
{
    internal static unsafe class GekkoNative
    {
        private const string Library = "GekkoNet";
        private const CallingConvention Convention = CallingConvention.Cdecl;

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte gekko_create(GekkoSessionHandle** session, GekkoSessionType sessionType);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte gekko_destroy(GekkoSessionHandle** session);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern void gekko_start(GekkoSessionHandle* session, GekkoConfig* config);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern void gekko_net_adapter_set(GekkoSessionHandle* session, GekkoNetAdapter* adapter);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern int gekko_add_actor(GekkoSessionHandle* session, GekkoPlayerType player_type,
            GekkoNetAddress* addr);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte gekko_disconnect_actor(GekkoSessionHandle* session, int actor);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern void gekko_set_disconnect_timeout(GekkoSessionHandle* session, uint timeout);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern void gekko_set_local_delay(GekkoSessionHandle* session, int player, byte delay);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern void gekko_set_runahead(GekkoSessionHandle* session, byte runahead);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern void gekko_set_input_prediction_window(GekkoSessionHandle* session, byte window);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern void gekko_add_local_input(GekkoSessionHandle* session, int player, void* input);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern GekkoGameEvent** gekko_update_session(GekkoSessionHandle* session, int* count);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern GekkoSessionEvent** gekko_session_events(GekkoSessionHandle* session, int* count);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern float gekko_frames_ahead(GekkoSessionHandle* session);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern int gekko_spectator_buffered_frames(GekkoSessionHandle* session);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern void gekko_network_stats(GekkoSessionHandle* session, int player,
            GekkoNetworkStats* stats);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern void gekko_rollback_stats(GekkoSessionHandle* session, GekkoRollbackStats* stats);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern void gekko_network_poll(GekkoSessionHandle* session);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte gekko_start_recording(GekkoSessionHandle* session, byte save_initial_state,
            byte disable_compression);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte* gekko_stop_recording(GekkoSessionHandle* session, uint* length);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte* gekko_peek_recording(GekkoSessionHandle* session, uint* length);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte gekko_record_checksums(GekkoSessionHandle* session, uint interval);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte gekko_set_replay_user_data(GekkoSessionHandle* session, void* data, uint length);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte gekko_load_replay(GekkoSessionHandle* session, byte* replay_data, uint length);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte* gekko_replay_user_data(GekkoSessionHandle* session, uint* length);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte gekko_enable_rewind(GekkoSessionHandle* session, uint max_frames, uint interval);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte gekko_set_playback_speed(GekkoSessionHandle* session, float speed);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte gekko_seek(GekkoSessionHandle* session, int frame);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte gekko_playback_position(GekkoSessionHandle* session, int* frame, int* first,
            int* last);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern void gekko_set_log_callback(GekkoLogCallback callback);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern void gekko_default_logger(GekkoLogLevel level, byte* message);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte gekko_default_logger_set_file(byte* path);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern GekkoNetAdapter* gekko_default_adapter(ushort port);

        [DllImport(Library, CallingConvention = Convention)]
        internal static extern byte gekko_default_adapter_destroy();
    }
}