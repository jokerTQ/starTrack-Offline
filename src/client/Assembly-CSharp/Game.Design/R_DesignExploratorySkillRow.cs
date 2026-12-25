using Game.Core.Design;
using TitanUtil;

namespace Game.Design
{
	public struct R_DesignExploratorySkillRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__STATUS = 3;

		private int _name;

		private int _target_type;

		private int _type;

		private int _icon;

		private int _group;

		private int _level;

		private int _chance;

		private int _max_chance;

		private int _upgrade_request;

		private int _skillup_id;

		private int _note;

		private int _is_enable;

		private int[] _status;

		private int _id;

		private bool _mbIsAvailable;

		public int Name => _name;

		public int Type => _type;

		public int Icon => _icon;

		public int Group => _group;

		public int Level => _level;

		public int Chance => _chance;

		public int Note => _note;

		public int[] Status => _status;

		public int Id => _id;

		public int TargetType => _target_type;

		public int MaxChance => _max_chance;

		public int UpgradeRequest => _upgrade_request;

		public int SkillupId => _skillup_id;

		public R_DesignExploratorySkillRow(byte[] aryBys, ref int iPos)
		{
			_name = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_target_type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_icon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_level = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_chance = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_max_chance = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_upgrade_request = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skillup_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_note = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_is_enable = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_status = new int[3];
			for (int i = 0; i < _status.Length; i++)
			{
				_status[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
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
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 3; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			if (_type != 1 && _is_enable == 1)
			{
				Log.Error("this e_skill is enable but the type is not = 1 in row id = {0}", Id);
			}
		}

		public void Dispose()
		{
			_status = null;
		}
	}
}
