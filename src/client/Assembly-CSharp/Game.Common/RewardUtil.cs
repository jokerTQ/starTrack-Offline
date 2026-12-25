using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.RewardReport;
using Game.Gui.Panel;
using Game.Player.Achievement;
using Game.Player.Trigger.Action;
using TitanUtil;

namespace Game.Common
{
	public static class RewardUtil
	{
		public static List<RRewardReport> GetMailReward(int mailID)
		{
			if (!RTDesignUtil.MailForm.HasRow(mailID))
			{
				Log.Warn("Invalid mail ID {0} to get reward", mailID);
				return new List<RRewardReport>();
			}
			return GetGiftBoxReward(RTDesignUtil.MailForm.GetRow(mailID).GiftBoxId);
		}

		public static List<RRewardReport> GetGiftBoxReward(int gbID, bool withoutAccumulate = false)
		{
			return (!withoutAccumulate) ? GetRewardReportItemsByGiftBox(gbID) : GetRewardReportItemsByGiftBoxWithoutAccumulate(gbID);
		}

		public static List<RRewardReport> GetQuestReward(int questID)
		{
			if (!RTDesignUtil.QuestForm.HasRow(questID))
			{
				Log.Warn("Invalid quest ID {0} to get reward", questID);
				return new List<RRewardReport>();
			}
			return GetTriggerReward(RTDesignUtil.QuestForm.GetRow(questID).TriggerOnReward);
		}

		public static List<RRewardReport> GetTriggerReward(int tgID)
		{
			return GetRewardReportItemsByTrigger(tgID);
		}

		public static List<RRewardReport> GetAchievementReward(List<int> achvIDList)
		{
			return GetRewardReportItemsByAchievementList(achvIDList);
		}

		public static void ShowRewards(List<RRewardReport> items, string subTitle = "", ReportType type = ReportType.QuickBattlePreview, Action cb = null)
		{
			CReportData cReportData = new CReportData();
			cReportData.Type = type;
			cReportData.OverWriteSubTitle = subTitle;
			cReportData.ItemList = items;
			cReportData.ConfirmCallback = cb;
			ShowRewardReport(cReportData);
		}

		public static void ShowMailRewardContent(int mailID, string subTitle = "", ReportType type = ReportType.LoginBonus, Action cb = null)
		{
			CReportData cReportData = new CReportData();
			cReportData.Type = type;
			cReportData.OverWriteSubTitle = subTitle;
			cReportData.ItemList = GetMailReward(mailID);
			cReportData.ConfirmCallback = cb;
			ShowRewardReport(cReportData);
		}

		public static void ShowGiftBoxRewardContent(int gbID, string subTitle = "", ReportType type = ReportType.LoginBonus, Action cb = null)
		{
			CReportData cReportData = new CReportData();
			cReportData.Type = type;
			cReportData.OverWriteSubTitle = subTitle;
			cReportData.ItemList = GetGiftBoxReward(gbID);
			cReportData.ConfirmCallback = cb;
			ShowRewardReport(cReportData);
		}

		public static void ShowQuestRewardContent(int questID, string subTitle = "", ReportType type = ReportType.Delegation, Action cb = null)
		{
			CReportData cReportData = new CReportData();
			cReportData.Type = type;
			cReportData.OverWriteSubTitle = subTitle;
			cReportData.ItemList = GetQuestReward(questID);
			cReportData.ConfirmCallback = cb;
			cReportData.id = questID;
			ShowRewardReport(cReportData);
		}

		public static void ShowTriggerRewardContent(int tgID, string subTitle = "", ReportType type = ReportType.Delegation, Action cb = null)
		{
			CReportData cReportData = new CReportData();
			cReportData.Type = type;
			cReportData.OverWriteSubTitle = subTitle;
			cReportData.ItemList = GetTriggerReward(tgID);
			cReportData.ConfirmCallback = cb;
			ShowRewardReport(cReportData);
		}

		public static void ShowAchievementRewardContent(int achvID, string subTitle = "", ReportType type = ReportType.Delegation, Action cb = null)
		{
			List<int> list = new List<int>();
			list.Add(achvID);
			List<int> achvIDList = list;
			CReportData cReportData = new CReportData();
			cReportData.Type = type;
			cReportData.OverWriteSubTitle = subTitle;
			cReportData.ItemList = GetAchievementReward(achvIDList);
			cReportData.ConfirmCallback = cb;
			ShowRewardReport(cReportData);
		}

		public static void ShowEndlessTowerRewardContent(int questID, string subTitle = "", ReportType type = ReportType.EndlessTowerComplete, Action cb = null)
		{
			CReportData cReportData = new CReportData();
			cReportData.Type = type;
			cReportData.OverWriteSubTitle = subTitle;
			cReportData.ItemList = GetQuestReward(questID);
			cReportData.ConfirmCallback = cb;
			ShowRewardReport(cReportData);
		}

		public static void ShowRewardReport(CReportData data)
		{
			BR.GCorePanelMgr.LaunchPanel("panel_reward_report", PanelAnchor.Center, OnPanelRewardReportLaunched, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, data);
		}

		private static List<RRewardReport> GetRewardReportItemsByGiftBox(int gbID)
		{
			List<RRewardReport> list = new List<RRewardReport>();
			if (!RTDesignUtil.GiftboxForm.HasRow(gbID))
			{
				Log.Warn("Invalid gift box ID {0} to get reward", gbID);
				return list;
			}
			R_DesignGiftboxRow row = RTDesignUtil.GiftboxForm.GetRow(gbID);
			using (Dictionary<Game.Player.Currency.CurrencyType, int>.KeyCollection.Enumerator enumerator = row.Currency.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					list.Add(new RRewardReport(RewardReportItemType.Currency, (int)enumerator.Current, row.Currency[enumerator.Current]));
				}
			}
			using (Dictionary<int, int>.KeyCollection.Enumerator enumerator2 = row.Items.Keys.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					list.Add(new RRewardReport(RewardReportItemType.Item, enumerator2.Current, row.Items[enumerator2.Current]));
				}
			}
			using (Dictionary<int, int>.KeyCollection.Enumerator enumerator3 = row.Roles.Keys.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					list.Add(new RRewardReport(RewardReportItemType.Role, enumerator3.Current, row.Roles[enumerator3.Current]));
				}
				return list;
			}
		}

		private static List<RRewardReport> GetRewardReportItemsByGiftBoxWithoutAccumulate(int gbID)
		{
			List<RRewardReport> list = new List<RRewardReport>();
			if (!RTDesignUtil.GiftboxForm.HasRow(gbID))
			{
				Log.Warn("Invalid gift box ID {0} to get reward", gbID);
				return list;
			}
			R_DesignGiftboxRow row = RTDesignUtil.GiftboxForm.GetRow(gbID);
			int[] rawTypes = row.RawTypes;
			int[] rawIDs = row.RawIDs;
			int[] rawAmounts = row.RawAmounts;
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < rawTypes.Length; i++)
			{
				if (i < rawIDs.Length && i < rawAmounts.Length && rawIDs[i] > 0 && rawAmounts[i] > 0)
				{
					switch (rawTypes[i])
					{
					case 1:
						list.Insert(num, new RRewardReport(RewardReportItemType.Currency, rawIDs[i], rawAmounts[i]));
						num++;
						num2++;
						break;
					case 2:
						list.Insert(num2, new RRewardReport(RewardReportItemType.Item, rawIDs[i], rawAmounts[i]));
						num2++;
						break;
					case 3:
						list.Add(new RRewardReport(RewardReportItemType.Role, rawIDs[i], rawAmounts[i]));
						break;
					}
				}
			}
			return list;
		}

		private static List<RRewardReport> GetRewardReportItemsByTrigger(int tgID)
		{
			List<RRewardReport> list = new List<RRewardReport>();
			if (!RTDesignUtil.TriggerForm.HasRow(tgID))
			{
				Log.Warn("Invalid trigger ID {0} to get reward", tgID);
				return list;
			}
			ITriggerAction[] actions = RTDesignUtil.TriggerForm.GetActions(tgID, 8195);
			if (actions != null && actions.Length > 0)
			{
				for (int i = 0; i < actions.Length; i++)
				{
					ModifyLevelXpAction modifyLevelXpAction = actions[i] as ModifyLevelXpAction;
					list.Add(new RRewardReport(RewardReportItemType.Level, (int)modifyLevelXpAction.Type, modifyLevelXpAction.Val));
				}
			}
			actions = RTDesignUtil.TriggerForm.GetActions(tgID, 8352);
			if (actions != null && actions.Length > 0)
			{
				for (int j = 0; j < actions.Length; j++)
				{
					CreateRoleAction createRoleAction = actions[j] as CreateRoleAction;
					list.Add(new RRewardReport(RewardReportItemType.Role, createRoleAction.ID, createRoleAction.Amount));
				}
			}
			actions = RTDesignUtil.TriggerForm.GetActions(tgID, 8209);
			if (actions != null && actions.Length > 0)
			{
				for (int k = 0; k < actions.Length; k++)
				{
					OpenGiftboxAction openGiftboxAction = actions[k] as OpenGiftboxAction;
					list.AddRange(GetRewardReportItemsByGiftBox(openGiftboxAction.Id));
				}
			}
			return list;
		}

		private static bool TryGetRewardReportItemByAchievement(int achvID, out RRewardReport report)
		{
			report = default(RRewardReport);
			Achievement achievement = SingletonBase<PlayerAchievement>.Instance.GetAchievement(achvID);
			if (achievement == null)
			{
				return false;
			}
			if (achievement.Design.RewardType == 0)
			{
				return false;
			}
			if (achievement.Design.RewardType == 1)
			{
				report = new RRewardReport(RewardReportItemType.Currency, achievement.Design.RewardID, achievement.Design.RewardAmount);
			}
			else if (achievement.Design.RewardType == 6)
			{
				report = new RRewardReport(RewardReportItemType.Energy, achievement.Design.RewardID, achievement.Design.RewardAmount);
			}
			else if (achievement.Design.RewardType == 5)
			{
				report = new RRewardReport(RewardReportItemType.Level, achievement.Design.RewardID, achievement.Design.RewardAmount);
			}
			else if (achievement.Design.RewardType == 2)
			{
				report = new RRewardReport(RewardReportItemType.Item, achievement.Design.RewardID, achievement.Design.RewardAmount);
			}
			else
			{
				if (achievement.Design.RewardType != 3)
				{
					Log.Warn("Invalid achievement reward type {0}", achievement.Design.RewardType);
					return false;
				}
				report = new RRewardReport(RewardReportItemType.Role, achievement.Design.RewardID, achievement.Design.RewardAmount);
			}
			return true;
		}

		private static List<RRewardReport> GetRewardReportItemsByAchievementList(List<int> achvIDList)
		{
			List<RRewardReport> list = new List<RRewardReport>();
			for (int i = 0; i < achvIDList.Count; i++)
			{
				if (!TryGetRewardReportItemByAchievement(achvIDList[i], out var report))
				{
					Log.Warn("Null reward report item from achv ID = {0}", achvIDList[i]);
					continue;
				}
				bool flag = false;
				for (int j = 0; j < list.Count; j++)
				{
					if (report.Type == list[j].Type && report.ID == list[j].ID)
					{
						list[j] = RRewardReport.AddAmount(list[j], report);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(report);
				}
			}
			return list;
		}

		private static void OnPanelRewardReportLaunched(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			CReportData reportData = (CReportData)args[0];
			PanelRewardReport panel = BR.GCorePanelMgr.GetPanel<PanelRewardReport>();
			panel.ShowRewardReport(reportData);
		}
	}
}
