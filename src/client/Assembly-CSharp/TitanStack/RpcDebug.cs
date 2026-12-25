#define LOG_DEBUG
using System;
using System.Collections.Generic;
using System.Text;
using TitanUtil;
using rpc;

namespace TitanStack
{
	public static class RpcDebug
	{
		private static string OutputEmptyArgument = "<Empty Argument>";

		private static string assemble_args<T>(List<T> t, Converter<T, string> f)
		{
			if (t.Count == 0)
			{
				return OutputEmptyArgument;
			}
			StringBuilder stringBuilder = new StringBuilder("[ ");
			stringBuilder.Append(string.Join(", ", t.ConvertAll(f).ToArray()));
			stringBuilder.Append(" ]");
			return stringBuilder.ToString();
		}

		private static string output_args(List<uint> t)
		{
			return assemble_args(t, (uint v) => v.ToString());
		}

		private static string output_args(List<int> t)
		{
			return assemble_args(t, (int v) => v.ToString());
		}

		private static string output_args(List<ulong> t)
		{
			return assemble_args(t, (ulong v) => v.ToString());
		}

		private static string output_args(List<long> t)
		{
			return assemble_args(t, (long v) => v.ToString());
		}

		private static string output_args(List<double> t)
		{
			return assemble_args(t, (double v) => v.ToString());
		}

		private static string output_args(List<byte[]> t)
		{
			return assemble_args(t, (byte[] v) => BitConverter.ToString(v));
		}

		public static void dump(string caption, string name, Rpc r)
		{
			Log.Raw("[{0}] {1} ({2})", caption, name, r.index);
			for (int i = 0; i < r.uint32.Count; i++)
			{
				Rpc.UInt32 uInt = r.uint32[i];
				Log.Raw("  uint32 [{0}]: {1}", i, output_args(uInt.args));
			}
			for (int j = 0; j < r.sint32.Count; j++)
			{
				Rpc.SInt32 sInt = r.sint32[j];
				Log.Raw("  sint32 [{0}]: {1}", j, output_args(sInt.args));
			}
			for (int k = 0; k < r.uint64.Count; k++)
			{
				Rpc.UInt64 uInt2 = r.uint64[k];
				Log.Raw("  uint64 [{0}]: {1}", k, output_args(uInt2.args));
			}
			for (int l = 0; l < r.sint64.Count; l++)
			{
				Rpc.SInt64 sInt2 = r.sint64[l];
				Log.Raw("  sint64 [{0}]: {1}", l, output_args(sInt2.args));
			}
			for (int m = 0; m < r.@double.Count; m++)
			{
				Rpc.Double @double = r.@double[m];
				Log.Raw("  double [{0}]: {1}", m, output_args(@double.args));
			}
			for (int n = 0; n < r.@string.Count; n++)
			{
				Rpc.String @string = r.@string[n];
				Log.Raw("  string [{0}]: {1}", n, output_args(@string.args));
			}
		}
	}
}
