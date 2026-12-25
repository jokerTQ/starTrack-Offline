using System.IO;
using titan;

namespace TitanStack
{
	public static class Protocol
	{
		private static TitanProto proto = new TitanProto();

		public static byte[] encode(Client msg, out int size)
		{
			MemoryStream memoryStream = new MemoryStream();
			proto.Serialize(memoryStream, msg);
			size = (int)memoryStream.Length;
			return memoryStream.GetBuffer();
		}

		public static Client decode(byte[] buf, int size)
		{
			MemoryStream source = new MemoryStream(buf, 0, size);
			return proto.Deserialize(source, null, typeof(Client)) as Client;
		}
	}
}
