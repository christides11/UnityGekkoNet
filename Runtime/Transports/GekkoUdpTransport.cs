using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using UnityEngine;
using UnityGekkoNet.Runtime.Types;

namespace UnityGekkoNet.Runtime
{
    public sealed class GekkoUdpTransport : IGekkoTransport
    {
        private readonly int localPeer;
        private readonly int port;
        private readonly Dictionary<int, IPEndPoint> peers = new();
        private readonly Dictionary<IPEndPoint, int> addresses = new();
        private readonly List<GekkoPacket> received = new();
        private readonly byte[] sendBuffer = new byte[65507];
        private UdpClient client;

        public int GetLocalPeer() => localPeer;
        
        public GekkoUdpTransport(int localPeer, int port)
        {
            this.localPeer = localPeer;
            this.port = port;
        }

        public void AddPeer(int peer, string ip, int port)
        {
            var endpoint = new IPEndPoint(IPAddress.Parse(ip), port);
            peers.Add(peer, endpoint);
            addresses.Add(endpoint, peer);
        }

        public void Open()
        {
            if (client != null)
                throw new InvalidOperationException("Transport already open.");
            
            client = new UdpClient(port);
        }

        public void Close()
        {
            client?.Dispose();
            client = null;
            received.Clear();
        }

        public void Send(int peer, ReadOnlySpan<byte> packet)
        {
            if (client == null) return;
            if (!peers.TryGetValue(peer, out var endpoint))
                return;
            
            packet.CopyTo(sendBuffer);
            client.Send(sendBuffer, packet.Length, endpoint);
        }

        public void Poll()
        {
            if (client == null)
                return;

            try
            {
                while (client.Available > 0)
                {
                    IPEndPoint sender = null;
                    byte[] data = client.Receive(ref sender);
                    if (!addresses.TryGetValue(sender, out int peer))
                        continue;

                    Receive(peer, data);
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        public void Receive(int peer, byte[] packet)
        {
            received.Add(new GekkoPacket { peer = peer, bytes = packet });
        }

        public IEnumerable<GekkoPacket> TakeReceived()
        {
            var receivedCopy = new List<GekkoPacket>(received);
            received.Clear();
            return receivedCopy;
        }
    }
}