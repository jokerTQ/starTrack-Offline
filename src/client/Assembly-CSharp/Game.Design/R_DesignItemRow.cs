using System;
using Defines;
using Game.Core.Design;
using Game.Item;

namespace Game.Design
{
	public struct R_DesignItemRow : IDesignRTRow
	{
		private int _itemName;

		private int _icon;

		private int _rarity;

		private int _order;

		private BytesString _action_script;

		private int _class;

		private int _backpack_stack;

		private int _storage_stack;

		private int _buy;

		private int _sell;

		private int _sellCost;

		private int _setting;

		private int _action;

		private int _param1;

		private int _param2;

		private int _param3;

		private int _delay;

		private int _enhancedItem;

		private int _note1;

		private int _note2;

		private int _avgIcon;

		private int _dropInformation;

		private int _id;

		private ItemStruct _itemStruct;

		private bool _mbIsAvailable;

		private static readonly string[] colors = new string[7] { "[000000]", "[FFFFFF]", "[80FF00]", "[40C0FF]", "[C040FF]", "[FFC040]", "[FF4080]" };

		public int Icon => _icon;

		public int Rarity => _rarity;

		public int Order => _order;

		public int Class => _class;

		public int Buy => _buy;

		public int Sell => _sell;

		public int SellCost => _sellCost;

		public int Action => _action;

		public int Param1 => _param1;

		public int Param2 => _param2;

		public int Param3 => _param3;

		public int Delay => _delay;

		public int EnhancedItem => _enhancedItem;

		public int AvgIcon => _avgIcon;

		public int DropInformation => _dropInformation;

		public int Id => _id;

		public int itemNameID => _itemName;

		public string ItemName
		{
			get
			{
				string text = RTDesignUtil.TextForm.GetText(_itemName);
				if (Class == 5 && Param2 > 0)
				{
					text = $"{text} +{Param2}";
				}
				int num = _rarity;
				if (num < 0)
				{
					num = 0;
				}
				if (num > 6)
				{
					num = 6;
				}
				return "[c]" + colors[num] + text + "[-][/c]";
			}
		}

		public string ItemName2
		{
			get
			{
				string text = RTDesignUtil.TextForm.GetText(_itemName);
				if (Class == 5 && Param2 > 0)
				{
					text = $"{text} +{Param2}";
				}
				return text;
			}
		}

		public string ActionScript => _action_script.ToString();

		public int BackpackStack => _backpack_stack;

		public int StorageStack => _storage_stack;

		public int BattleGroup => RTDesignUtil.ItemSettingForm.GetRow(_setting).BattleGroup;

		public int BackpackGroup => RTDesignUtil.ItemSettingForm.GetRow(_setting).BackpackGroup;

		public int StorageGroup => RTDesignUtil.ItemSettingForm.GetRow(_setting).StorageGroup;

		public string Note1
		{
			get
			{
				if (_note1 == 0)
				{
					return string.Empty;
				}
				return RTDesignUtil.TextForm.GetText(_note1);
			}
		}

		public string Note2
		{
			get
			{
				if (_note2 == 0)
				{
					return string.Empty;
				}
				return RTDesignUtil.TextForm.GetText(_note2);
			}
		}

		public ItemStruct ItemStruct
		{
			get
			{
				if (_itemStruct == null)
				{
					_itemStruct = new ItemStruct(this);
				}
				return _itemStruct;
			}
		}

		public R_DesignItemRow(byte[] aryBys, ref int iPos)
		{
			_itemName = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_icon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rarity = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_order = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_action_script = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_class = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_backpack_stack = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_storage_stack = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_buy = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sell = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sellCost = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_setting = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_action = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_param1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_param2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_param3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_delay = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_enhancedItem = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_note1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_note2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_avgIcon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_dropInformation = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_itemStruct = null;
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
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public bool IsEnhanceItem()
		{
			if (_class == 12)
			{
				return true;
			}
			if (_class == 13)
			{
				return true;
			}
			return false;
		}

		public void OnParsed()
		{
		}

		public void Dispose()
		{
			_itemStruct = null;
			_action_script.Dispose();
		}

		public static string GetRarityColorStr(string org, int rarity)
		{
			return "[c]" + colors[Math.Min(6, Math.Max(0, rarity))] + org + "[-][/c]";
		}
	}
}
