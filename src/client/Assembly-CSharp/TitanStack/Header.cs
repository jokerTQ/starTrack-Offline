using System;
using TitanUtil;

namespace TitanStack
{
	public class Header
	{
		private static byte ChkSumKey = 92;

		private static byte ChkSumMod = 30;

		private static byte MsgTypeMul = 3;

		private static int ChkSumLen = 1;

		private static int MsgTypeLen = 1;

		private static int MsgSizeLen = 4;

		private static int HeaderLen = ChkSumLen + MsgTypeLen + MsgSizeLen;

		private byte type;

		private uint size;

		public static int Length
		{
			get
			{
				return HeaderLen;
			}
			private set
			{
			}
		}

		public byte message_type
		{
			get
			{
				return type;
			}
			private set
			{
			}
		}

		public uint message_size
		{
			get
			{
				return size;
			}
			private set
			{
			}
		}

		private static byte calc_chksum(byte msg_type, uint msg_size)
		{
			return (byte)(((msg_type * MsgTypeMul + msg_size) % (int)ChkSumMod) ^ (int)ChkSumKey);
		}

		private static void uint2byte(uint s, out byte b1, out byte b2, out byte b3, out byte b4)
		{
			if (BitConverter.IsLittleEndian)
			{
				b1 = (byte)(s >> 24);
				b2 = (byte)(s >> 16);
				b3 = (byte)(s >> 8);
				b4 = (byte)(s & 0xFFu);
			}
			else
			{
				b4 = (byte)(s >> 24);
				b3 = (byte)(s >> 16);
				b2 = (byte)(s >> 8);
				b1 = (byte)(s & 0xFFu);
			}
		}

		private static uint byte2uint(byte b1, byte b2, byte b3, byte b4)
		{
			return (uint)((!BitConverter.IsLittleEndian) ? ((b4 << 24) + (b3 << 16) + (b2 << 8) + b1) : ((b1 << 24) + (b2 << 16) + (b3 << 8) + b4));
		}

		public static void encode(byte msg_type, uint msg_size, byte[] buf)
		{
			buf[0] = calc_chksum(msg_type, msg_size);
			buf[1] = msg_type;
			uint2byte(msg_size, out buf[2], out buf[3], out buf[4], out buf[5]);
		}

		public static byte[] encode(byte msg_type, uint msg_size)
		{
			byte[] array = new byte[HeaderLen];
			encode(msg_type, msg_size, array);
			return array;
		}

		public bool decode(byte[] buf)
		{
			byte b = buf[0];
			byte msg_type = buf[1];
			uint msg_size = byte2uint(buf[2], buf[3], buf[4], buf[5]);
			byte b2 = calc_chksum(msg_type, msg_size);
			if (b != b2)
			{
				Log.Error("invalid header checksum, 0x{0:x} expected, got 0x{1:x}", b, b2);
				return false;
			}
			type = msg_type;
			size = msg_size;
			return true;
		}
	}
}
