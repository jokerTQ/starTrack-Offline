using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignItemIconRow : IDesignRTRow
	{
		private BytesString _iconSprite;

		private int _id;

		private bool _mbIsAvailable;

		public int Id => _id;

		public string ItemIconSprite => _iconSprite.ToString();

		public R_DesignItemIconRow(byte[] aryBys, ref int iPos)
		{
			_iconSprite = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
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
			_iconSprite.Dispose();
		}
	}
}
