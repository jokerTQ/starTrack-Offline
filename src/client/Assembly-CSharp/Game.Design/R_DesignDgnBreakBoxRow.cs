using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignDgnBreakBoxRow : IDesignRTRow
	{
		private BytesString _skin;

		private int _id;

		private bool _mbIsAvailable;

		public string Skin => _skin.ToString();

		public int Id => _id;

		public R_DesignDgnBreakBoxRow(byte[] aryBys, ref int iPos)
		{
			_skin = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void Dispose()
		{
		}

		public void OnParsed()
		{
		}
	}
}
