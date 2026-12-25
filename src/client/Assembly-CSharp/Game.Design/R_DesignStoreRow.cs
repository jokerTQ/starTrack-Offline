using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignStoreRow : IDesignRTRow
	{
		private int _city;

		private int _storeType;

		private BytesString _background;

		private int _bgm;

		private BytesString _npc;

		private int _textId;

		private int _id;

		private bool _mbIsAvailable;

		public int City => _city;

		public int StoreType => _storeType;

		public string Background => _background.ToString();

		public int Bgm => _bgm;

		public string Npc => _npc.ToString();

		public int TextId => _textId;

		public int Id => _id;

		public string Text => RTDesignUtil.TextForm.GetRow(_textId).Text;

		public R_DesignStoreRow(byte[] aryBys, ref int iPos)
		{
			_city = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_storeType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_background = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_bgm = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_npc = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_textId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
		}

		public void Dispose()
		{
			_background.Dispose();
			_npc.Dispose();
		}
	}
}
