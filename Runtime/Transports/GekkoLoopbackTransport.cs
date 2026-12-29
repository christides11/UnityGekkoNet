using System;
using System.Collections.Generic;
using UnityGekkoNet.Runtime.Types;

namespace UnityGekkoNet.Runtime
{
    public class GekkoLoopbackTransport : IGekkoTransport
    {
        public void Open()
        {
            throw new NotImplementedException();
        }

        public void Close()
        {
            throw new NotImplementedException();
        }

        public int GetLocalPeer()
        {
            throw new NotImplementedException();
        }

        public void Send(int peer, ReadOnlySpan<byte> packet)
        {
            throw new NotImplementedException();
        }

        public void Poll()
        {
            throw new NotImplementedException();
        }

        public void Receive(int peer, byte[] packet)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<GekkoPacket> TakeReceived()
        {
            throw new NotImplementedException();
        }
    }
}