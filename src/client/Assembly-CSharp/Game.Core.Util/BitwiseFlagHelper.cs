using System.Collections.Generic;

namespace Game.Core.Util
{
	public static class BitwiseFlagHelper
	{
		public static bool HasFlag(int values, int flag)
		{
			return (values & flag) == flag;
		}

		public static int SetFlag(int value, int flag)
		{
			return value |= flag;
		}

		public static int SetFlags(int value, params int[] flags)
		{
			for (int i = 0; i < flags.Length; i++)
			{
				value = SetFlag(value, flags[i]);
			}
			return value;
		}

		public static int UnsetFlag(int value, int flag)
		{
			return value &= ~flag;
		}

		public static int UnsetFlags(int value, params int[] flags)
		{
			for (int i = 0; i < flags.Length; i++)
			{
				value = UnsetFlag(value, flags[i]);
			}
			return value;
		}

		public static int ToValue(params bool[] flags)
		{
			int num = 0;
			for (int i = 0; i < flags.Length; i++)
			{
				if (flags[i])
				{
					num += 1 << (i & 0x1F);
				}
			}
			return num;
		}

		public static List<int> GetFlags(int value, params int[] flags)
		{
			return GetFlags(value, new List<int>(flags));
		}

		public static List<int> GetFlags(int value, List<int> flags)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < flags.Count; i++)
			{
				if (HasFlag(value, flags[i]))
				{
					list.Add(flags[i]);
				}
			}
			return list;
		}
	}
}
