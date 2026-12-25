using System.Collections.Generic;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignEnhancedItemRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__SYNTHETICREQUIREMENT = 6;

		private int _equippedTimes;

		private int _group;

		private int _nextItem;

		private int _levelGroup;

		private int _upgradePrice;

		private int _expGroup;

		private int[] _syntheticRequirement;

		private int _syntheticPrice;

		private int _syntheticBox;

		private int _syntheticText;

		private int _id;

		private Dictionary<int, int> _syntheticReq;

		private bool _mbIsAvailable;

		public int EquippedTimes => _equippedTimes;

		public int Group => _group;

		public int NextItem => _nextItem;

		public int LevelGroup => _levelGroup;

		public int UpgradePrice => _upgradePrice;

		public int ExpGroup => _expGroup;

		public int SyntheticPrice => _syntheticPrice;

		public int SyntheticBox => _syntheticBox;

		public int SyntheticText => _syntheticText;

		public int Id => _id;

		public Dictionary<int, int> SyntheticRequirement => _syntheticReq;

		public R_DesignEnhancedItemRow(byte[] aryBys, ref int iPos)
		{
			_equippedTimes = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_nextItem = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_levelGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_upgradePrice = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_expGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_syntheticRequirement = new int[6];
			for (int i = 0; i < _syntheticRequirement.Length; i++)
			{
				_syntheticRequirement[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_syntheticPrice = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_syntheticBox = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_syntheticText = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_syntheticReq = null;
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
			for (int i = 0; i < 6; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int i = 0; i < _syntheticRequirement.Length; i++)
			{
				int num = _syntheticRequirement[i];
				if (num != 0)
				{
					if (!dictionary.ContainsKey(num))
					{
						dictionary.Add(num, 0);
					}
					Dictionary<int, int> dictionary2;
					Dictionary<int, int> dictionary3 = (dictionary2 = dictionary);
					int key;
					int key2 = (key = num);
					key = dictionary2[key];
					dictionary3[key2] = key + 1;
				}
			}
			_syntheticReq = dictionary;
		}

		public void Dispose()
		{
			_syntheticRequirement = null;
			if (_syntheticReq != null)
			{
				_syntheticReq.Clear();
			}
			_syntheticReq = null;
		}
	}
}
