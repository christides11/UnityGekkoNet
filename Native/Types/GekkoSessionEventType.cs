namespace UnityGekkoNet.Native
{
    public enum GekkoSessionEventType : int
    {
        GekkoEmptySessionEvent = -1,
        GekkoPlayerSyncing,
        GekkoPlayerConnected,
        GekkoPlayerDisconnected,
        GekkoSessionStarted,
        GekkoSpectatorPaused,
        GekkoSpectatorUnpaused,
        GekkoDesyncDetected,
        GekkoReplayFinished,
        GekkoReplayDesync
    }
}