using System;
using System.Collections.Generic;
using System.Text;
using TitanUtil;
using rpc;

namespace TitanStack
{
	public static class RpcUtil
	{
		public static readonly uint RpcArrayElmMax = 32u;

		private static Encoding BinaryEnc = Encoding.UTF8;

		private static void check_array_elm<T>(List<T> vs)
		{
			if (vs != null && vs.Count > RpcArrayElmMax)
			{
				string text = $"rpc array elm count({vs.Count}) limit({RpcArrayElmMax}) exceeded";
				Log.Error(text);
				throw new Exception(text);
			}
		}

		public static void push_uint32(Rpc r, uint v)
		{
			Rpc.UInt32 uInt = new Rpc.UInt32();
			uInt.args.Add(v);
			r.uint32.Add(uInt);
		}

		public static void push_uint32_array(Rpc r, List<uint> vs)
		{
			check_array_elm(vs);
			Rpc.UInt32 uInt = new Rpc.UInt32();
			if (vs != null)
			{
				uInt.args.AddRange(vs);
			}
			r.uint32.Add(uInt);
		}

		public static uint pop_uint32(Rpc r, int idx)
		{
			return r.uint32[idx].args[0];
		}

		public static bool TryPop_uint32(Rpc r, int idx, out uint uOut)
		{
			uOut = 0u;
			if (idx < 0 || idx >= r.uint32.Count)
			{
				return false;
			}
			if (r.uint32[idx] == null)
			{
				return false;
			}
			if (r.uint32[idx].args == null)
			{
				return false;
			}
			uOut = r.uint32[idx].args[0];
			return true;
		}

		public static List<uint> pop_uint32_array(Rpc r, int idx)
		{
			return r.uint32[idx].args;
		}

		public static void push_sint32(Rpc r, int v)
		{
			Rpc.SInt32 sInt = new Rpc.SInt32();
			sInt.args.Add(v);
			r.sint32.Add(sInt);
		}

		public static void push_sint32_array(Rpc r, List<int> vs)
		{
			check_array_elm(vs);
			Rpc.SInt32 sInt = new Rpc.SInt32();
			if (vs != null)
			{
				sInt.args.AddRange(vs);
			}
			r.sint32.Add(sInt);
		}

		public static int pop_sint32(Rpc r, int idx)
		{
			return r.sint32[idx].args[0];
		}

		public static List<int> pop_sint32_array(Rpc r, int idx)
		{
			return r.sint32[idx].args;
		}

		public static void push_uint64(Rpc r, ulong v)
		{
			Rpc.UInt64 uInt = new Rpc.UInt64();
			uInt.args.Add(v);
			r.uint64.Add(uInt);
		}

		public static void push_uint64_array(Rpc r, List<ulong> vs)
		{
			check_array_elm(vs);
			Rpc.UInt64 uInt = new Rpc.UInt64();
			if (vs != null)
			{
				uInt.args.AddRange(vs);
			}
			r.uint64.Add(uInt);
		}

		public static ulong pop_uint64(Rpc r, int idx)
		{
			return r.uint64[idx].args[0];
		}

		public static List<ulong> pop_uint64_array(Rpc r, int idx)
		{
			return r.uint64[idx].args;
		}

		public static void push_sint64(Rpc r, long v)
		{
			Rpc.SInt64 sInt = new Rpc.SInt64();
			sInt.args.Add(v);
			r.sint64.Add(sInt);
		}

		public static void push_sint64_array(Rpc r, List<long> vs)
		{
			check_array_elm(vs);
			Rpc.SInt64 sInt = new Rpc.SInt64();
			if (vs != null)
			{
				sInt.args.AddRange(vs);
			}
			r.sint64.Add(sInt);
		}

		public static long pop_sint64(Rpc r, int idx)
		{
			return r.sint64[idx].args[0];
		}

		public static List<long> pop_sint64_array(Rpc r, int idx)
		{
			return r.sint64[idx].args;
		}

		public static void push_double(Rpc r, double v)
		{
			Rpc.Double @double = new Rpc.Double();
			@double.args.Add(v);
			r.@double.Add(@double);
		}

		public static void push_double_array(Rpc r, List<double> vs)
		{
			check_array_elm(vs);
			Rpc.Double @double = new Rpc.Double();
			if (vs != null)
			{
				@double.args.AddRange(vs);
			}
			r.@double.Add(@double);
		}

		public static double pop_double(Rpc r, int idx)
		{
			return r.@double[idx].args[0];
		}

		public static List<double> pop_double_array(Rpc r, int idx)
		{
			return r.@double[idx].args;
		}

		public static void push_bytes(Rpc r, byte[] v)
		{
			Rpc.String @string = new Rpc.String();
			@string.args.Add(v);
			r.@string.Add(@string);
		}

		public static void push_bytes_array(Rpc r, List<byte[]> vs)
		{
			check_array_elm(vs);
			Rpc.String @string = new Rpc.String();
			if (vs != null)
			{
				@string.args.AddRange(vs);
			}
			r.@string.Add(@string);
		}

		public static byte[] pop_bytes(Rpc r, int idx)
		{
			return r.@string[idx].args[0];
		}

		public static List<byte[]> pop_bytes_array(Rpc r, int idx)
		{
			return r.@string[idx].args;
		}

		public static void push_string(Rpc r, string v)
		{
			Rpc.String @string = new Rpc.String();
			@string.args.Add(BinaryEnc.GetBytes(v));
			r.@string.Add(@string);
		}

		public static void push_string_array(Rpc r, List<string> vs)
		{
			check_array_elm(vs);
			Rpc.String @string = new Rpc.String();
			if (vs != null)
			{
				List<byte[]> collection = vs.ConvertAll((string s) => BinaryEnc.GetBytes(s));
				@string.args.AddRange(collection);
			}
			r.@string.Add(@string);
		}

		public static string pop_string(Rpc r, int idx)
		{
			return BinaryEnc.GetString(r.@string[idx].args[0]);
		}

		public static List<string> pop_string_array(Rpc r, int idx)
		{
			return r.@string[idx].args.ConvertAll((byte[] b) => BinaryEnc.GetString(b));
		}
	}
}
