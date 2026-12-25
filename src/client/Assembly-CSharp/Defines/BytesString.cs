using System;
using System.Text;

namespace Defines
{
	public struct BytesString
	{
		public static bool FUseCopy = false;

		private static BytesString _empty = default(BytesString);

		private byte[] _marySrcBytes;

		private int _miStartPos;

		private ushort _musLen;

		public static BytesString Empty => _empty;

		public byte[] CurBytes => _marySrcBytes;

		public BytesString(byte[] arySrc, int iStart, ushort usLen)
		{
			_musLen = usLen;
			if (!FUseCopy)
			{
				_miStartPos = iStart;
				_marySrcBytes = arySrc;
			}
			else
			{
				_miStartPos = 0;
				_marySrcBytes = new byte[usLen];
				Buffer.BlockCopy(arySrc, iStart, _marySrcBytes, 0, usLen);
			}
		}

		public void Dispose()
		{
			_marySrcBytes = null;
		}

		public override string ToString()
		{
			if (_marySrcBytes != null && _marySrcBytes.Length > 0)
			{
				return Encoding.UTF8.GetString(_marySrcBytes, _miStartPos, _musLen);
			}
			return string.Empty;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (obj is string)
			{
				return ToString().Equals(obj);
			}
			return ToString().Equals(obj.ToString());
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public bool IsNullOrEmpty()
		{
			return _marySrcBytes == null || _marySrcBytes.Length <= 0;
		}
	}
}
