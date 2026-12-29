using UnityGekkoNet.Native;

namespace UnityGekkoNet.Runtime
{
    public unsafe class GekkoSession
    {
        private GekkoSessionHandle* sessionHandle;
        internal GekkoSessionHandle* Handle => sessionHandle;

        private PacketRouter router = new PacketRouter();
        
        // Local play.
        public void Start()
        {
            
        }

        // Online, called by the host.
        public void StartOnline(int[] peerIds)
        {
            
        }

        // Watch a match.
        public void Spectate(int hostPeer = 1)
        {
            
        }
        
        // Play a recording.
        public void StartReplay(string path)
        {
            
        }

        // Save the replay so far, mid-match.
        public string SaveReplay()
        {
            return null;
        }

        public bool Seek(int toTick)
        {
            return false;
        }
        
        public void SetTransport(IGekkoTransport transport)
        {
            router.Attach(transport, this);
        }
        
        public IGekkoTransport GetTransport()
        {
            return router.Transport;
        }
    }
}