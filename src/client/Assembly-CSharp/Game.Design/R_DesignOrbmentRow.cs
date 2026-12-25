using System;
using System.Collections.Generic;
using System.Linq;
using Defines;
using Game.Core.Design;
using Game.Player.Common;
using Game.Player.Orbment;

namespace Game.Design
{
	public struct R_DesignOrbmentRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__LINKS = 4;

		private const byte C_FIELD_LEN__SLOTELEMENTTYPES = 6;

		private const byte C_FIELD_LEN__SLOTDEFAULTRANKS = 6;

		private const byte C_FIELD_LEN__SLOTDEFAULTQUARTZS = 6;

		private const byte C_FIELD_LEN__SLOTCOSTSONUNLOCK = 6;

		private const byte C_FIELD_LEN__SLOTEPSONUNLOCK = 6;

		private const byte C_FIELD_LEN__SLOTCOSTSONUPGRADE = 6;

		private const byte C_FIELD_LEN__SLOTEPSONUPGRADE = 6;

		private int _defaultMasterQuartz;

		private BytesString[] _links;

		private ElementType[] _slotElementTypes;

		private int[] _slotDefaultRanks;

		private int[] _slotDefaultQuartzs;

		private int[] _slotCostsOnUnlock;

		private int[] _slotEpsOnUnlock;

		private BytesString[] _slotCostsOnUpgrade;

		private BytesString[] _slotEpsOnUpgrade;

		private int _id;

		private Dictionary<int, int[]> _linkLookup;

		private Dictionary<int, int> _slotDefaultRanksLookup;

		private Dictionary<int, int> _slotDefaultQuartzsLookup;

		private Dictionary<int, int[]> _slotCostsOnUpgradeLookup;

		private Dictionary<int, int[]> _slotEpsOnUpgradeLookup;

		private bool _mbIsAvailable;

		public int Id => _id;

		public R_DesignOrbmentRow(byte[] aryBys, ref int iPos)
		{
			_defaultMasterQuartz = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_links = new BytesString[4];
			for (int i = 0; i < _links.Length; i++)
			{
				ref BytesString reference = ref _links[i];
				reference = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			}
			_slotElementTypes = new ElementType[6];
			for (int j = 0; j < _slotElementTypes.Length; j++)
			{
				_slotElementTypes[j] = (ElementType)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_slotDefaultRanks = new int[6];
			for (int k = 0; k < _slotDefaultRanks.Length; k++)
			{
				_slotDefaultRanks[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_slotDefaultQuartzs = new int[6];
			for (int l = 0; l < _slotDefaultQuartzs.Length; l++)
			{
				_slotDefaultQuartzs[l] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_slotCostsOnUnlock = new int[6];
			for (int m = 0; m < _slotCostsOnUnlock.Length; m++)
			{
				_slotCostsOnUnlock[m] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_slotEpsOnUnlock = new int[6];
			for (int n = 0; n < _slotEpsOnUnlock.Length; n++)
			{
				_slotEpsOnUnlock[n] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_slotCostsOnUpgrade = new BytesString[6];
			for (int num = 0; num < _slotCostsOnUpgrade.Length; num++)
			{
				ref BytesString reference2 = ref _slotCostsOnUpgrade[num];
				reference2 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			}
			_slotEpsOnUpgrade = new BytesString[6];
			for (int num2 = 0; num2 < _slotEpsOnUpgrade.Length; num2++)
			{
				ref BytesString reference3 = ref _slotEpsOnUpgrade[num2];
				reference3 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_linkLookup = null;
			_slotDefaultRanksLookup = null;
			_slotDefaultQuartzsLookup = null;
			_slotCostsOnUpgradeLookup = null;
			_slotEpsOnUpgradeLookup = null;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 4; i++)
			{
				DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			}
			for (int j = 0; j < 6; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 6; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int l = 0; l < 6; l++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int m = 0; m < 6; m++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int n = 0; n < 6; n++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int num = 0; num < 6; num++)
			{
				DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			}
			for (int num2 = 0; num2 < 6; num2++)
			{
				DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public bool HasDefaultMasterQuartz()
		{
			return _defaultMasterQuartz > 0;
		}

		public bool HasLink(int i)
		{
			return _linkLookup.ContainsKey(i);
		}

		public bool HasSlotDefaultQuartz(int slot)
		{
			return _slotDefaultQuartzsLookup.ContainsKey(slot);
		}

		public bool HasSlotCostOnUnlock(int slot)
		{
			if (slot <= 0 || slot > _slotCostsOnUnlock.Length)
			{
				return false;
			}
			return GetSlotCostOnUnlock(slot) > 0;
		}

		public bool HasSlotCostOnUpgrade(int slot, int rank)
		{
			if (!_slotCostsOnUpgradeLookup.ContainsKey(slot))
			{
				return false;
			}
			if (rank <= 0 || rank > _slotCostsOnUpgradeLookup[slot].Length)
			{
				return false;
			}
			return GetSlotCostOnUpgrade(slot, rank) > 0;
		}

		public int GetDefaultMasterQuartz()
		{
			return _defaultMasterQuartz;
		}

		public int[] GetLink(int i)
		{
			return (!HasLink(i)) ? new int[0] : _linkLookup[i];
		}

		public ElementType GetSlotElementType(int slot)
		{
			return (slot > 0 && slot <= _slotElementTypes.Length) ? _slotElementTypes[slot - 1] : ElementType.Void;
		}

		public int GetSlotDefaultQuartz(int slot)
		{
			return _slotDefaultQuartzsLookup[slot];
		}

		public int GetSlotDefaultRank(int slot)
		{
			return _slotDefaultRanksLookup.ContainsKey(slot) ? _slotDefaultRanksLookup[slot] : 0;
		}

		public int GetSlotMaxRank(int slot)
		{
			return _slotCostsOnUpgradeLookup.ContainsKey(slot) ? (_slotCostsOnUpgradeLookup[slot].Length + 1) : 0;
		}

		public int GetSlotCostOnUnlock(int slot)
		{
			return _slotCostsOnUnlock[slot - 1];
		}

		public int GetSlotCostOnUpgrade(int slot, int rank)
		{
			return _slotCostsOnUpgradeLookup[slot][rank - 1];
		}

		public int GetSlotEpOnUnlock(int slot)
		{
			return (slot > 0 && slot <= _slotEpsOnUnlock.Length) ? _slotEpsOnUnlock[slot - 1] : 0;
		}

		public int GetSlotEpOnUpgrade(int slot, int rank)
		{
			if (!_slotEpsOnUpgradeLookup.ContainsKey(slot))
			{
				return 0;
			}
			if (rank <= 0 || rank > _slotEpsOnUpgradeLookup[slot].Length)
			{
				return 0;
			}
			return _slotEpsOnUpgradeLookup[slot][rank - 1];
		}

		public void OnParsed()
		{
			CheckQuartz(_defaultMasterQuartz);
			ParseLinks();
			ParseSlots();
		}

		public void Dispose()
		{
			if (_linkLookup != null && _linkLookup.Count > 0)
			{
				_linkLookup.Clear();
			}
			_linkLookup = null;
			if (_slotDefaultRanksLookup != null && _slotDefaultRanksLookup.Count > 0)
			{
				_slotDefaultRanksLookup.Clear();
			}
			_slotDefaultRanksLookup = null;
			if (_slotDefaultQuartzsLookup != null && _slotDefaultQuartzsLookup.Count > 0)
			{
				_slotDefaultQuartzsLookup.Clear();
			}
			_slotDefaultQuartzsLookup = null;
			if (_slotCostsOnUpgradeLookup != null && _slotCostsOnUpgradeLookup.Count > 0)
			{
				_slotCostsOnUpgradeLookup.Clear();
			}
			_slotCostsOnUpgradeLookup = null;
			if (_slotEpsOnUpgradeLookup != null && _slotEpsOnUpgradeLookup.Count > 0)
			{
				_slotEpsOnUpgradeLookup.Clear();
			}
			_slotEpsOnUpgradeLookup = null;
			_links = null;
			_slotElementTypes = null;
			_slotDefaultRanks = null;
			_slotDefaultQuartzs = null;
			_slotCostsOnUnlock = null;
			_slotEpsOnUnlock = null;
			_slotCostsOnUpgrade = null;
			_slotEpsOnUpgrade = null;
		}

		private void CheckQuartz(int quartzItemId)
		{
			if (quartzItemId > 0 && !RTDesignUtil.ItemForm.HasRow(quartzItemId))
			{
				throw new Exception(string.Format("Quartz item ID {0} doesn't exist in '{1}' form", quartzItemId, "R_DesignItemForm"));
			}
		}

		private void ParseLinks()
		{
			_linkLookup = new Dictionary<int, int[]>();
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int i = 0; i < 4; i++)
			{
				if (_links[i].IsNullOrEmpty())
				{
					continue;
				}
				int[] array = SplitToIntArray(_links[i].ToString());
				foreach (int num in array)
				{
					if (num != 0)
					{
						if (dictionary.ContainsKey(num))
						{
							throw new Exception($"Slot {num} already exist in link {dictionary[num]}");
						}
						dictionary[num] = i;
					}
				}
				if (!OrbmentUtil.IsValidLink(array))
				{
					throw new Exception($"Invalid link {i} detected");
				}
				_linkLookup[i] = array;
			}
		}

		private void ParseSlots()
		{
			_slotDefaultRanksLookup = new Dictionary<int, int>();
			for (int i = 0; i < _slotDefaultRanks.Length; i++)
			{
				int key = i + 1;
				_slotDefaultRanksLookup[key] = _slotDefaultRanks[i];
			}
			_slotDefaultQuartzsLookup = new Dictionary<int, int>();
			for (int j = 0; j < _slotDefaultQuartzs.Length; j++)
			{
				int num = _slotDefaultQuartzs[j];
				if (num > 0)
				{
					CheckQuartz(num);
					int key2 = j + 1;
					_slotDefaultQuartzsLookup[key2] = _slotDefaultQuartzs[j];
				}
			}
			_slotCostsOnUpgradeLookup = new Dictionary<int, int[]>();
			for (int k = 0; k < _slotCostsOnUpgrade.Length; k++)
			{
				int key3 = k + 1;
				_slotCostsOnUpgradeLookup[key3] = SplitToIntArray(_slotCostsOnUpgrade[k].ToString());
			}
			_slotEpsOnUpgradeLookup = new Dictionary<int, int[]>();
			for (int l = 0; l < _slotEpsOnUpgrade.Length; l++)
			{
				int key4 = l + 1;
				_slotEpsOnUpgradeLookup[key4] = SplitToIntArray(_slotEpsOnUpgrade[l].ToString());
			}
		}

		private int[] SplitToIntArray(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return new int[0];
			}
			return (from n in str.Split(',')
				select Convert.ToInt32(n)).ToArray();
		}

		private void CheckEnum(Type enumType, object v)
		{
			if (!Enum.IsDefined(enumType, v))
			{
				throw new Exception($"Value {v} is not a valid '{enumType}' enum");
			}
		}
	}
}
