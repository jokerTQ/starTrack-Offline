using Game.Core.Design;
using Game.Gacha;

namespace Game.Design
{
	public struct R_DesignGachaRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__ROLE = 10;

		private const byte C_FIELD_LEN__ROLERATIO = 10;

		private const byte C_FIELD_LEN__ROLENUMBER = 10;

		private const byte C_FIELD_LEN__UNLOCKMSG = 10;

		private int _gachaGroupId;

		private int _gachaLocked;

		private int _unlockNotify;

		private int _limitedSectionCheck;

		private int _limitedSectionRegacha;

		private int _jackpotEffect;

		private int _gachaRarity;

		private int[] _role;

		private int[] _roleRatio;

		private int[] _roleNumber;

		private int[] _unlockMsg;

		private int _id;

		public int TotalRole;

		public GachaData GachaData;

		public int TotalRatio;

		private bool _mbIsAvailable;

		public int GachaGroupId => _gachaGroupId;

		public int GachaLocked => _gachaLocked;

		public int UnlockNotify => _unlockNotify;

		public int LimitedSectionCheck => _limitedSectionCheck;

		public int LimitedSectionRegacha => _limitedSectionRegacha;

		public int JackpotEffect => _jackpotEffect;

		public int GachaRarity => _gachaRarity;

		public int[] Role => _role;

		public int[] RoleRatio => _roleRatio;

		public int[] RoleNumber => _roleNumber;

		public int[] UnlockMsg => _unlockMsg;

		public int Id => _id;

		public R_DesignGachaRow(byte[] aryBys, ref int iPos)
		{
			_gachaGroupId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_gachaLocked = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_unlockNotify = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_limitedSectionCheck = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_limitedSectionRegacha = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_jackpotEffect = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_gachaRarity = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_role = new int[10];
			for (int i = 0; i < _role.Length; i++)
			{
				_role[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_roleRatio = new int[10];
			for (int j = 0; j < _roleRatio.Length; j++)
			{
				_roleRatio[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_roleNumber = new int[10];
			for (int k = 0; k < _roleNumber.Length; k++)
			{
				_roleNumber[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_unlockMsg = new int[10];
			for (int l = 0; l < _unlockMsg.Length; l++)
			{
				_unlockMsg[l] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			TotalRole = 0;
			GachaData = null;
			TotalRatio = 0;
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
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 10; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 10; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 10; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int l = 0; l < 10; l++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			for (int i = 0; i < 10; i++)
			{
				TotalRole += RoleNumber[i];
				TotalRatio += RoleRatio[i];
			}
			GachaData = new GachaData(this);
		}

		public void Dispose()
		{
			_role = null;
			_roleRatio = null;
			_roleNumber = null;
			_unlockMsg = null;
		}
	}
}
