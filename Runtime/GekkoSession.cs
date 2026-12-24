using UnityEngine;
using UnityGekkoNet.Native;

namespace UnityGekkoNet.Runtime
{
    public unsafe class GekkoSession
    {
        private GekkoSessionHandle sessionHandle;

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
    }
}