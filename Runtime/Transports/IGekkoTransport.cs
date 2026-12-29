using System;
using System.Collections.Generic;
using UnityGekkoNet.Runtime.Types;

namespace UnityGekkoNet.Runtime
{
    public interface IGekkoTransport
    {
        void Open();
        void Close();

        int GetLocalPeer();
        void Send(int peer, ReadOnlySpan<byte> packet);
        void Poll();

        void Receive(int peer, byte[] packet);
        IEnumerable<GekkoPacket> TakeReceived();
    }
}