using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignSfxRow : IDesignRTRow
	{
		private BytesString _sfxName;

		private int _id;

		private bool _mbIsAvailable;

		public string SfxName => _sfxName.ToString();

		public int Id => _id;

		public R_DesignSfxRow(byte[] aryBys, ref int iPos)
		{
			_sfxName = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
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

		public void OnParsed()
		{
		}

		public void Dispose()
		{
			_sfxName.Dispose();
		}
	}
}
