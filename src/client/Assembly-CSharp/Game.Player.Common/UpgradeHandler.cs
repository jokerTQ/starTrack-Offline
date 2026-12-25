#define LOG_DEBUG
using Game.Core.Common;
using Game.Core.Player;
using Game.Design;
using Game.Player.Backpack;
using Game.Player.Currency;
using Game.Player.Quest;
using Game.Player.Role;
using TitanUtil;

namespace Game.Player.Common
{
	public sealed class UpgradeHandler : PlayerBase<UpgradeHandler>
	{
		private R_DesignUpgradeRow _upgradeData;

		private R_DesignCostRow _costData;

		private bool HasUpgradeId(int upgradeId)
		{
			if (!RTDesignUtil.UpgradeForm.HasRow(upgradeId))
			{
				return false;
			}
			_upgradeData = RTDesignUtil.UpgradeForm.GetRow(upgradeId);
			if (!_upgradeData.IsAvailable())
			{
				return false;
			}
			return true;
		}

		private bool HasCostId(int costId)
		{
			if (!RTDesignUtil.CostForm.HasRow(costId))
			{
				return false;
			}
			_costData = RTDesignUtil.CostForm.GetRow(costId);
			if (!_costData.IsAvailable())
			{
				return false;
			}
			return true;
		}

		public bool IsCurrencyEnough(int upgradeId)
		{
			if (!HasUpgradeId(upgradeId))
			{
				return false;
			}
			int cost = _upgradeData.Cost;
			if (!HasCostId(cost))
			{
				return false;
			}
			return SingletonBase<CostHandler>.Instance.IsCurrencyEnough(cost);
		}

		public bool IsItemEnough(int upgradeId, bool with_chance_item = false)
		{
			if (!HasUpgradeId(upgradeId))
			{
				return false;
			}
			int cost = _upgradeData.Cost;
			if (!HasCostId(cost))
			{
				return false;
			}
			if (!SingletonBase<CostHandler>.Instance.IsItemEnough(cost))
			{
				return false;
			}
			if (with_chance_item)
			{
				int chanceItem = _upgradeData.ChanceItem;
				int num = 1;
				if (chanceItem > 0)
				{
					int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(chanceItem);
					if (itemCount < num)
					{
						return false;
					}
				}
			}
			return true;
		}

		public bool IsConditionPass(int upgradeId, RoleData role)
		{
			if (!HasUpgradeId(upgradeId))
			{
				return false;
			}
			if (_upgradeData.Condition1 != 0)
			{
				if (_upgradeData.Condition1 == 1)
				{
					if (!CheckRoleLevel(_upgradeData.Param1, role))
					{
						return false;
					}
				}
				else if (_upgradeData.Condition1 == 2 && CheckQuestComplete(_upgradeData.Param1))
				{
					return false;
				}
			}
			if (_upgradeData.Condition2 != 0)
			{
				if (_upgradeData.Condition2 == 1)
				{
					if (!CheckRoleLevel(_upgradeData.Param2, role))
					{
						return false;
					}
				}
				else if (_upgradeData.Condition2 == 2 && !CheckQuestComplete(_upgradeData.Param2))
				{
					return false;
				}
			}
			return true;
		}

		public bool CheckRoleLevel(int level, RoleData role)
		{
			if (level == 0)
			{
				return true;
			}
			if (role == null)
			{
				return false;
			}
			if (role.level < level)
			{
				Log.Debug("player level is " + role.level + ", less than " + level);
				return false;
			}
			return true;
		}

		public bool CheckQuestComplete(int questId)
		{
			if (questId == 0)
			{
				return true;
			}
			if (QuestUtil.GetStatus(questId) != QuestStatus.Completed)
			{
				Log.Debug("player quest" + questId + "is " + QuestUtil.GetStatus(questId));
				return false;
			}
			return true;
		}

		public int GetCostCurrency(int upgradeId, CurrencyType currType)
		{
			if (!HasUpgradeId(upgradeId))
			{
				return 0;
			}
			int cost = _upgradeData.Cost;
			if (!HasCostId(cost))
			{
				return 0;
			}
			for (int i = 0; i < 8; i++)
			{
				if (_costData.CurrType[i] == (int)currType)
				{
					return _costData.CurrAmount[i];
				}
			}
			return 0;
		}
	}
}
