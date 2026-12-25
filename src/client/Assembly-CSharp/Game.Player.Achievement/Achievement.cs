using System;
using System.Collections.Generic;
using Game.Common;
using Game.Design;
using Game.Player.Currency;
using Game.Player.Energy;
using Game.Player.Level;
using Game.Player.Trigger;
using TitanUtil;

namespace Game.Player.Achievement
{
	public sealed class Achievement
	{
		public int ID;

		public int Percentage;

		public bool IsAchieved;

		public bool IsUnrewarded;

		public DateTime AchievedDate;

		public List<Achievement> Children;

		public R_DesignAchievementRow Design => RTDesignUtil.AchievementForm.GetRow(ID);

		public string Name => (!IsAchieved) ? CommonUtil.GetText(Design.AchvNameBefore) : ((Design.AchvNameAfter == 0) ? CommonUtil.GetText(Design.AchvNameBefore) : CommonUtil.GetText(Design.AchvNameAfter));

		public string Description => (!IsAchieved) ? CommonUtil.GetText(Design.AchvDescBefore) : ((Design.AchvDescAfter == 0) ? CommonUtil.GetText(Design.AchvDescBefore) : CommonUtil.GetText(Design.AchvDescAfter));

		public bool HasParent => Design.AchvParent > 0;

		public bool HasChildren => Children != null && Children.Count > 0;

		public string RewardName
		{
			get
			{
				string result = string.Empty;
				switch (Design.RewardType)
				{
				case 1:
					result = CurrencyUtil.GetCurrencyName((CurrencyType)Design.RewardID);
					break;
				case 6:
					result = EnergyUtil.GetEnergyName((EnergyType)Design.RewardID);
					break;
				case 5:
					result = LevelUtil.GetLevelName((LevelType)Design.RewardID);
					break;
				case 2:
					if (RTDesignUtil.ItemForm.HasRow(Design.RewardID))
					{
						result = RTDesignUtil.ItemForm.GetRow(Design.RewardID).ItemName;
						break;
					}
					Log.Warn("Invalid item ID {0}", Design.RewardID);
					break;
				case 3:
					if (RTDesignUtil.RoleForm.HasRow(Design.RewardID))
					{
						result = RTDesignUtil.RoleForm.GetRow(Design.RewardID).Name;
						break;
					}
					Log.Warn("Invalid role ID {0}", Design.RewardID);
					break;
				default:
					Log.Warn("Invalid reward type to get reward name", Design.RewardType);
					break;
				case 0:
					break;
				}
				return result;
			}
		}

		public int RewardSpriteID
		{
			get
			{
				int num = 0;
				if (Design.RewardType != 0)
				{
					if (Design.RewardType == 1)
					{
						num = CurrencyUtil.GetCurrencySpriteID((CurrencyType)Design.RewardID);
					}
					else if (Design.RewardType == 6)
					{
						num = EnergyUtil.GetEnergySpriteID((EnergyType)Design.RewardID);
					}
					else if (Design.RewardType == 5)
					{
						num = LevelUtil.GetLevelSpriteID((LevelType)Design.RewardID);
					}
					else if (Design.RewardType == 2)
					{
						if (RTDesignUtil.ItemForm.HasRow(Design.RewardID))
						{
							R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(Design.RewardID);
							num = row.Icon;
							if (num == 0 && row.Class == 8)
							{
								num = 95;
							}
						}
						else
						{
							Log.Warn("Invalid item ID {0}", Design.RewardID);
						}
					}
					else if (Design.RewardType == 3)
					{
						num = 96;
					}
					else
					{
						Log.Warn("Invalid reward type to get reward sprite ID", Design.RewardType);
					}
				}
				return num;
			}
		}

		public bool IsTriggerPass => Design.AchvTrigger == 0 || TriggerUtil.IsTriggerable(Design.AchvTrigger);

		public bool Shareable => Design.Shareable == 1;

		~Achievement()
		{
			Children = null;
		}

		public void InsertChild(Achievement child)
		{
			if (Children == null)
			{
				Children = new List<Achievement>();
			}
			for (int i = 0; i < Children.Count; i++)
			{
				if (Children[i].ID == child.ID)
				{
					return;
				}
				if (Children[i].ID > child.ID)
				{
					Children.Insert(i, child);
					return;
				}
			}
			Children.Add(child);
		}
	}
}
