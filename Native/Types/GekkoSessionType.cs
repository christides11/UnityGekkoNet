namespace UnityGekkoNet.Native
{
    public enum GekkoSessionType : int
    {
        GekkoGameSession, // session for an active player.
        GekkoStressSession, // session to test your local simulation for state desyncs.
        GekkoSpectateSession, // session for spectators watching an active player.
        GekkoReplaySession, // session which plays back a recorded replay.
    }
}