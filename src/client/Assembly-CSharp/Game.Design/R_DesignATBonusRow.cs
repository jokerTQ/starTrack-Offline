using Game.Core.Design;
using Game.Player.Battle;

namespace Game.Design
{
	public struct R_DesignATBonusRow : IDesignRTRow
	{
		private int _case;

		private int _icon;

		private int _num;

		private int _info;

		private int _id;

		public ATBonusCase Case;

		public string Icon;

		public string Info;

		private bool _mbIsAvailable;

		public int Num => _num;

		public int Id => _id;

		public R_DesignATBonusRow(byte[] aryBys, ref int iPos)
		{
			_case = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_icon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_num = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_info = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			Case = ATBonusCase.None;
			Icon = null;
			Info = null;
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
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			Case = (ATBonusCase)_case;
			Icon = RTDesignUtil.SpriteForm.GetRow(_icon).Sprite;
			Info = RTDesignUtil.SpriteForm.GetRow(_info).Sprite;
		}

		public void Dispose()
		{
			Case = ATBonusCase.None;
			Icon = null;
			Info = null;
		}
	}
}
