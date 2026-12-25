using System.Collections.Generic;
using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignGuildBuildEquipRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__ITEMIDS = 7;

		private const byte C_FIELD_LEN__ITEMCOUNTS = 7;

		private const byte C_FIELD_LEN__ITEMEXPS = 7;

		private int _group;

		private int _eqSubType;

		private int _sort;

		private int _level;

		private BytesString _icon;

		private int _nameID;

		private int _lockLV;

		private int _needXP;

		private int[] _itemIDs;

		private int[] _itemCounts;

		private int[] _itemExps;

		private int _param;

		private int _id;

		public Dictionary<int, int[]> ItemToXP;

		private bool _mbIsAvailable;

		public int group => _group;

		public int eqSubType => _eqSubType;

		public int sort => _sort;

		public int level => _level;

		public string icon => _icon.ToString();

		public int nameID => _nameID;

		public int lockLV => _lockLV;

		public int needXP => _needXP;

		public int param => _param;

		public int Id => _id;

		public R_DesignGuildBuildEquipRow(byte[] aryBys, ref int iPos)
		{
			_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_eqSubType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sort = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_level = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_icon = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_nameID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_lockLV = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_needXP = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_itemIDs = new int[7];
			for (int i = 0; i < _itemIDs.Length; i++)
			{
				_itemIDs[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_itemCounts = new int[7];
			for (int j = 0; j < _itemCounts.Length; j++)
			{
				_itemCounts[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_itemExps = new int[7];
			for (int k = 0; k < _itemExps.Length; k++)
			{
				_itemExps[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_param = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			ItemToXP = new Dictionary<int, int[]>();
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
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 7; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 7; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 7; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			if (ItemToXP == null)
			{
				ItemToXP = new Dictionary<int, int[]>();
			}
			for (int i = 0; i < 7; i++)
			{
				if (_itemIDs[i] > 0)
				{
					ItemToXP.Add(_itemIDs[i], new int[2]
					{
						_itemCounts[i],
						_itemExps[i]
					});
				}
			}
		}

		public void Dispose()
		{
			if (ItemToXP != null && ItemToXP.Count > 0)
			{
				for (int i = 0; i < ItemToXP.Count; i++)
				{
					ItemToXP[i] = null;
				}
				ItemToXP.Clear();
			}
			ItemToXP = null;
			_itemIDs = null;
			_itemExps = null;
			_itemCounts = null;
		}
	}
}
