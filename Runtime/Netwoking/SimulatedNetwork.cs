namespace UnityGekkoNet.Runtime
{
    public struct SimulatedNetwork
    {
        public int latencyMs;
        public int jitterMs;
        public int packetLossPercent;

        public bool IsActive()
        {
            return latencyMs > 0 || jitterMs > 0 || packetLossPercent > 0;
        }
    }
}