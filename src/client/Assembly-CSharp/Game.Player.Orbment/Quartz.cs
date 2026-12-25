using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Item;
using Game.Player.Common;
using Game.Player.Role;
using UnityEngine;

namespace Game.Player.Orbment
{
	public class Quartz
	{
		private R_DesignQuartzRow _row;

		private int _xp;

		private int _lv;

		private R_DesignQuartzRow Row
		{
			get
			{
				if (!_row.IsAvailable())
				{
					_row = RTDesignUtil.QuartzForm.GetRow(Id);
				}
				return _row;
			}
		}

		public int Id { get; private set; }

		public string Name
		{
			get
			{
				if (Item == null)
				{
					return string.Empty;
				}
				return RTDesignUtil.ItemForm.GetRow(Item.Id).ItemName;
			}
		}

		public ItemStruct Item { get; private set; }

		public QuartzType Type => Row.Type;

		public ElementType ElementType => Row.ElementType;

		public int Group => Row.Group;

		public int Icon => Row.Icon;

		public int Rank => Row.Rank;

		public Dictionary<int, int> Elements => Row.GetElements();

		public Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> Attrs => Row.GetAttrs();

		public int XpCap => Row.XpOnUpgrade;

		public int Xp
		{
			get
			{
				return _xp;
			}
			set
			{
				_xp = Mathf.Clamp(value, 0, XpCap);
			}
		}

		public int Lv
		{
			get
			{
				return _lv;
			}
			set
			{
				_lv = value;
			}
		}

		public int CostOnUpgrade
		{
			get
			{
				if (!Row.HasCostOnUpgrade())
				{
					throw new OrbmentException(48);
				}
				return Row.CostOnUpgrade;
			}
		}

		public Quartz(int itemId)
		{
			Id = OrbmentUtil.GetQuartzId(itemId);
			Item = new ItemStruct(itemId);
			Xp = 0;
			Lv = 0;
		}

		public Quartz(ItemStruct item)
		{
			Id = OrbmentUtil.GetQuartzId(item.Id);
			Item = item.Clone();
			int xp = 0;
			if (item.Attr != null && item.Attr.ContainsKey("xp"))
			{
				xp = Convert.ToInt32(item.Attr["xp"]);
			}
			Xp = xp;
			QuartzItem quartzItem = new QuartzItem(item);
			Lv = quartzItem.Lv;
		}

		public bool HasGroup()
		{
			return Row.HasGroup();
		}

		public bool HasIcon()
		{
			return Row.HasIcon();
		}

		public bool HasCostOnUpgrade()
		{
			return Row.HasCostOnUpgrade();
		}

		public string GetStatusDescOnTitle(int i)
		{
			return Row.GetStatusDescOnTitle(i);
		}

		public string GetStatusDescOnContent(int i)
		{
			return Row.GetStatusDescOnContent(i);
		}

		public bool IsUpgradable(bool checkXp = true, bool checkCost = true)
		{
			try
			{
				TestUpgrade(checkXp, checkCost);
				return true;
			}
			catch
			{
				return false;
			}
		}

		public void TestUpgrade(bool checkXp = true, bool checkCost = true)
		{
			if (Item == null)
			{
				throw new OrbmentException(38);
			}
			if (!Row.HasCostOnUpgrade() || !Row.HasRankOnUpgrade())
			{
				throw new OrbmentException(36, Id);
			}
			if (checkXp && Type == QuartzType.Master && Xp < XpCap)
			{
				throw new OrbmentException(37);
			}
			if (checkCost)
			{
				int costOnUpgrade = CostOnUpgrade;
				if (!SingletonBase<CostHandler>.Instance.IsCurrencyEnough(costOnUpgrade))
				{
					throw new OrbmentException(49);
				}
				if (!SingletonBase<CostHandler>.Instance.IsItemEnough(costOnUpgrade))
				{
					throw new OrbmentException(50);
				}
			}
		}
	}
}
