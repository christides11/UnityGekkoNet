using System;
using System.Collections.Generic;
using UnityGekkoNet.Native;
using UnityGekkoNet.Runtime.Types;

namespace UnityGekkoNet.Runtime
{
    public class PacketRouter
    {
        private enum PacketKind : byte
        {
            Game,
            Message,
            Ack
        }
        
        private struct PendingMessage
        {
            public int peer;
            public uint id;
            public byte[] packet;
            public long lastSent;
        }
        
        private struct DelayedPacket
        {
            public long release_msec;
            public GekkoPacket packet;
        }

        private struct ReceivedGamePacket
        {
            public int peer;
            public byte[] bytes;
            public GekkoNetResult result;
        }
        
        public static PacketRouter Active = null;
        public IGekkoTransport Transport { get; private set; } = null;

        public const long MESSAGE_RESEND_MSEC = 100;
        public const int MESSAGE_HEADER_SIZE = 5;

        private readonly List<GekkoPacket> gamePackets = new List<GekkoPacket>();
        private readonly List<ReceivedGamePacket> handedToGekko = new List<ReceivedGamePacket>();
        private readonly List<GekkoNetResult> results = new List<GekkoNetResult>();
        private readonly List<GekkoMessage> messages = new List<GekkoMessage>();
        private List<DelayedPacket> delayed = new List<DelayedPacket>();
        private readonly List<PendingMessage> pending = new List<PendingMessage>();
        private readonly Dictionary<int, HashSet<uint>> seenMessages = new Dictionary<int, HashSet<uint>>();
        private uint nextMessageId = 1;
        private Random random = new Random();

        private GekkoNetAdapter netAdapter;

        public unsafe GekkoNetAdapter* Adapter;
        
        public void Attach(IGekkoTransport transport, GekkoSession session)
        {
            Detach();
            this.Transport = transport;
            transport.Open();
        }

        public void Detach()
        {
            Transport?.Close();
            Transport = null;
            
            gamePackets.Clear();
            messages.Clear();
            delayed.Clear();
            pending.Clear();
            seenMessages.Clear();
        }

        public bool IsAttached()
        {
            return Transport != null;
        }
        
        public int LocalPeer()
        {
            if (Transport == null)
                return 0;

            return Transport.GetLocalPeer();
        }

        public void Poll()
        {
            if (Transport == null)
                return;
            
            Transport.Poll();
            
            ReceiveThroughSimulatedNetwork(Transport.TakeReceived());
            ResendUnackedPackets();
        }

        public List<GekkoMessage> TakeMessages()
        {
            var taken = new List<GekkoMessage>(messages);
            messages.Clear();
            return taken;
        }

        public void SendMessage(int peer)
        {
            if (Transport == null)
                return;

            byte[] encoded = new byte[10]; // TODO: Actual take and encode message.
            byte[] packet = new byte[MESSAGE_HEADER_SIZE + encoded.Length];
            packet[0] = (byte)PacketKind.Message;
            ByteReadWriters.WriteUInt32(packet, 1, nextMessageId);
            // TODO: write encoded content.
            
            Transport.Send(peer, packet);
            pending.Add(new PendingMessage()
            {
                peer = peer,
                id = nextMessageId,
                packet = packet,
                lastSent = GeneralHelpers.NowInMilliseconds()
            });
            nextMessageId++;
        }

        public void SendGamePacket(int peer, char data, int length)
        {
            if (Transport == null)
                return;

            byte[] packet = new byte[length+1];
            packet[0] = (byte)PacketKind.Game;
            // TODO: write data.
            
            Transport.Send(peer, packet);
        }

        private void ReceiveThroughSimulatedNetwork(IEnumerable<GekkoPacket> packets)
        {
            SimulatedNetwork network = new SimulatedNetwork(); // TODO: Get settings.

            if (!network.IsActive() && delayed.Count == 0)
            {
                foreach (var packet in packets)
                {
                    RouteReceivedPacket(packet);
                }
                return;
            }

            var now = GeneralHelpers.NowInMilliseconds();

            foreach (var packet in packets)
            {
                if (random.Next(100) < network.packetLossPercent)
                {
                    continue;
                }

                int delay = network.latencyMs + random.Next(network.jitterMs + 1);

                delayed.Add(new DelayedPacket()
                {
                    release_msec = now + delay,
                    packet = packet
                });
            }
            
            int startIndex = 0;
            for (int i = 0; i < delayed.Count; i++)
            {
                DelayedPacket entry = delayed[i];

                if (entry.release_msec <= now)
                {
                    RouteReceivedPacket(entry.packet);
                    continue;
                }

                if (startIndex != i)
                    delayed[startIndex] = entry;

                startIndex++;
            }
            
            delayed.RemoveRange(startIndex, delayed.Count-startIndex);
        }

        private void RouteReceivedPacket(GekkoPacket packet)
        {
            if (packet.bytes == null || packet.bytes.Length == 0)
                return;

            PacketKind kind = (PacketKind)packet.bytes[0];

            if (kind == PacketKind.Game)
            {
                gamePackets.Add(packet);
                return;
            }

            if (packet.bytes.Length < MESSAGE_HEADER_SIZE)
                return;

            uint id = ByteReadWriters.ReadUInt32(packet.bytes, 1);

            switch (kind)
            {
                case PacketKind.Ack:
                    pending.RemoveAll(message => message.peer == packet.peer && message.id == id);
                    return;
                case PacketKind.Message:
                    AckPacket(packet.peer, id);

                    if (!seenMessages.TryGetValue(packet.peer, out var seen))
                    {
                        seen = new HashSet<uint>();
                        seenMessages.Add(packet.peer, seen);
                    }
                    
                    if(!seen.Add(id)) 
                        return;
                    
                    messages.Add(new GekkoMessage()
                    {
                        peer = packet.peer,
                        type = 0
                    });
                    // TODO: Convert packet to correct message.
                    break;
            }
        }

        private void AckPacket(int peer, uint id)
        {
            byte[] ack = new byte[MESSAGE_HEADER_SIZE];
            ack[0] = (byte)PacketKind.Ack;
            ByteReadWriters.WriteUInt32(ack, 1, id);
            Transport.Send(peer, ack);
        }

        private void ResendUnackedPackets()
        {
            var now = GeneralHelpers.NowInMilliseconds();

            for (var index = 0; index < pending.Count; index++)
            {
                var message = pending[index];
                if (now - message.lastSent < MESSAGE_RESEND_MSEC)
                    continue;

                Transport.Send(message.peer, message.packet);
                message.lastSent = now;
                pending[index] = message;
            }
        }

        /*
        private unsafe GekkoNetResult** HandGamePacketsToGekko(int* length)
        {
            handedToGekko.Clear();
            results.Clear();

            handedToGekko.Capacity = gamePackets.Count;
            results.Capacity = gamePackets.Count;

            foreach (var packet in gamePackets)
            {
                handedToGekko.Add(new ReceivedGamePacket()
                {
                    peer = packet.peer,
                    bytes = packet.bytes,
                    result = new GekkoNetResult()
                });
            }
            gamePackets.Clear();

            for (int i = 0; i < handedToGekko.Count; i++)
            {
                var packet = handedToGekko[i];
                packet.result.addr.data = &packet.peer;
                packet.result.addr.size = sizeof(int);
                packet.result.data = packet.bytes;
                packet.result.data_len = packet.bytes.Length;
                results.Add(&packet.result);
            }

            *length = int(results.Count);
            return results;
        }*/
    }
}
