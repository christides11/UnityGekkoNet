using System;

namespace UnityGekkoNet.Runtime
{
    public static class ByteReadWriters
    {
        public static void WriteUInt32(byte[] bytes, int offset, uint value)
        {
            BitConverter.TryWriteBytes(bytes.AsSpan(offset, sizeof(uint)), value);
        }

        public static uint ReadUInt32(byte[] bytes, int offset)
        {
            return BitConverter.ToUInt32(bytes.AsSpan(offset, sizeof(uint)));
        }
    }
}