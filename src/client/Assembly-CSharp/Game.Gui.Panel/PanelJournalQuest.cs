using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.BracerJournal;
using Game.Gui.Component.BracerJournal.Labels;
using Game.Gui.Component.RewardReport;
using Game.Player.Backpack;
using Game.Player.Quest;
using Game.Player.Trigger.Condition;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelJournalQuest : PanelBase
	{
		private class StepDesc
		{
			public string Text;

			public Color Color;
		}

		[SerializeField]
		private UIQuestTabItem _questTabItem;

		[SerializeField]
		private UICustomScrollView _tabScrollView;

		[SerializeField]
		private UICustomGrid _tabGrid;

		[SerializeField]
		private UILabel _lbQuestLevel;

		[SerializeField]
		private UILabel _lbQuestName;

		[SerializeField]
		private UILabel _lbQuestClient;

		[SerializeField]
		private UILabel _lbQuestRewardInfo;

		[SerializeField]
		private UILabel _lbQuestState;

		[SerializeField]
		private UILabel _lbQuestSummery;

		[SerializeField]
		private UIQuestStepDescItem _stepDescItem;

		[SerializeField]
		private UIScrollView _stepFieldScrollView;

		[SerializeField]
		private UITable _stepFieldTable;

		[SerializeField]
		private UISprite _spStepBackground;

		[SerializeField]
		private UISprite _spCompleteStamp;

		[SerializeField]
		private UIRewardReportItem _rewardReportItem;

		[SerializeField]
		private UIScrollView _rewardItemScrollView;

		[SerializeField]
		private UIGrid _rewardItemGrid;

		private bool _initDone;

		private int _reviewingTabID;

		private int _postQuestID = -1;

		private List<R_DesignBooktabsRow> _mainTabRowList;

		private List<UIQuestTabItem> _questTabItemList;

		private List<UIQuestStepDescItem> _stepDescItemList;

		private List<UIRewardReportItem> _rewardReportItemList;

		private string _itemSlipt = "-#$#";

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			InitQuestTabItems();
			_initDone = true;
			if (_postQuestID == -1)
			{
				ShowContentOfFirstQuest();
			}
			else
			{
				ShowQuestContent(_postQuestID);
			}
		}

		protected override void OnPanelDisable()
		{
			_initDone = false;
			_postQuestID = -1;
		}

		protected override void OnPanelDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				ResetQuestTabItemList();
				_questTabItemList = null;
				_mainTabRowList = null;
				ResetStepDescItems();
				_stepDescItemList = null;
				ResetRewardReportItems();
				_rewardReportItemList = null;
			}
		}

		public void ShowQuestContent(int questID)
		{
			if (!_initDone)
			{
				_postQuestID = questID;
				return;
			}
			if (!SingletonBase<PlayerQuest>.Instance.HasQuest(questID))
			{
				Log.Warn("Quest {0} is not exist or has not started yet, show first quest instead", questID);
				ShowContentOfFirstQuest();
				return;
			}
			Dictionary<int, List<R_DesignBooktabsRow>> dictionary = RTDesignUtil.BooktabsForm.BooktabsMaintitleParamKey[2];
			if (!dictionary.ContainsKey(questID))
			{
				Log.Warn("Quest {0} is not defined in book tab form, show first quest instead", questID);
				ShowContentOfFirstQuest();
			}
			else
			{
				List<R_DesignBooktabsRow> list = dictionary[questID];
				QuestTabItemOnClickAction(list[0].Id);
			}
		}

		private void InitQuestTabItems()
		{
			_reviewingTabID = -1;
			_questTabItem.gameObject.SetGoActive(bActive: false);
			Dictionary<int, List<R_DesignBooktabsRow>> dictionary = RTDesignUtil.BooktabsForm.BooktabsMaintitleParamKey[2];
			Dictionary<int, R_DesignBooktabsRow> dictionary2 = new Dictionary<int, R_DesignBooktabsRow>();
			foreach (Quest item in SingletonBase<PlayerQuest>.Instance.IterateQuests())
			{
				if (!dictionary.ContainsKey(item.Id))
				{
					continue;
				}
				List<R_DesignBooktabsRow> list = dictionary[item.Id];
				for (int i = 0; i < list.Count; i++)
				{
					R_DesignBooktabsRow topLabel = GetTopLabel(list[i]);
					if (!dictionary2.ContainsKey(topLabel.Order))
					{
						dictionary2.Add(topLabel.Order, topLabel);
					}
				}
			}
			_mainTabRowList = new List<R_DesignBooktabsRow>();
			using (Dictionary<int, R_DesignBooktabsRow>.Enumerator enumerator2 = dictionary2.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					_mainTabRowList.Add(enumerator2.Current.Value);
				}
			}
			_mainTabRowList.Sort(DesignBooktabRowIdComparer);
			SetQuestTabItems(_mainTabRowList);
		}

		private static int DesignBooktabRowIdComparer(R_DesignBooktabsRow x, R_DesignBooktabsRow y)
		{
			return x.Id.CompareTo(y.Id);
		}

		private void SetQuestTabItems(List<R_DesignBooktabsRow> bookTabRowList)
		{
			ResetQuestTabItemList();
			for (int i = 0; i < bookTabRowList.Count; i++)
			{
				AddQuestTabItem(bookTabRowList[i]);
			}
			_tabScrollView.ResetPosition();
		}

		private void ResetQuestTabItemList()
		{
			if (_questTabItemList != null)
			{
				for (int i = 0; i < _questTabItemList.Count; i++)
				{
					_questTabItemList[i].gameObject.SetGoActive(bActive: false);
					Object.Destroy(_questTabItemList[i].gameObject);
				}
			}
			_questTabItemList = new List<UIQuestTabItem>();
		}

		private void AddQuestTabItem(R_DesignBooktabsRow row)
		{
			GameObject gameObject = _tabGrid.gameObject.AddChild(_questTabItem.gameObject);
			UIQuestTabItem component = gameObject.GetComponent<UIQuestTabItem>();
			if (component == null)
			{
				Log.Warn("Can not find component 'UIQuestTabItem' in gameobject");
				return;
			}
			component.gameObject.SetGoActive(bActive: true);
			component.SetBookTabRow(row);
			component.SetOnClickAction(QuestTabItemOnClickAction);
			_questTabItemList.Add(component);
		}

		private void QuestTabItemOnClickAction(int bookTabID)
		{
			if (!RTDesignUtil.BooktabsForm.HasRow(bookTabID))
			{
				Log.Warn("Invalid book tab ID {0}", bookTabID);
				return;
			}
			R_DesignBooktabsRow r_DesignBooktabsRow = RTDesignUtil.BooktabsForm.GetRow(bookTabID);
			Dictionary<int, List<R_DesignBooktabsRow>> dictionary = RTDesignUtil.BooktabsForm.BooktabsMaintitleBelongKey[2];
			if (r_DesignBooktabsRow.Titlelevel == 1)
			{
				List<R_DesignBooktabsRow> rowList = dictionary[bookTabID];
				r_DesignBooktabsRow = GetExistChildLabels(rowList);
			}
			if (!r_DesignBooktabsRow.IsAvailable())
			{
				Log.Warn("Target book tab row not found with book tab ID {0}", bookTabID);
			}
			else
			{
				if (r_DesignBooktabsRow.Id == _reviewingTabID)
				{
					return;
				}
				SetQuestContent(r_DesignBooktabsRow.Param);
				R_DesignBooktabsRow r_DesignBooktabsRow2 = default(R_DesignBooktabsRow);
				if (RTDesignUtil.BooktabsForm.HasRow(_reviewingTabID))
				{
					r_DesignBooktabsRow2 = RTDesignUtil.BooktabsForm.GetRow(_reviewingTabID);
				}
				bool flag = !r_DesignBooktabsRow2.IsAvailable() || r_DesignBooktabsRow2.Belong != r_DesignBooktabsRow.Belong;
				_reviewingTabID = r_DesignBooktabsRow.Id;
				if (!flag)
				{
					return;
				}
				List<R_DesignBooktabsRow> list = new List<R_DesignBooktabsRow>();
				for (int i = 0; i < _mainTabRowList.Count; i++)
				{
					list.Add(_mainTabRowList[i]);
					if (_mainTabRowList[i].Id != r_DesignBooktabsRow.Belong)
					{
						continue;
					}
					List<R_DesignBooktabsRow> list2 = dictionary[r_DesignBooktabsRow.Belong];
					for (int j = 0; j < list2.Count; j++)
					{
						int param = list2[j].Param;
						if (SingletonBase<PlayerQuest>.Instance.HasQuest(param))
						{
							list.Add(list2[j]);
						}
					}
				}
				SetQuestTabItems(list);
			}
		}

		private void ShowContentOfFirstQuest()
		{
			if (_mainTabRowList.Count > 0)
			{
				QuestTabItemOnClickAction(_mainTabRowList[0].Id);
			}
		}

		private void SetQuestContent(int questID)
		{
			if (!SingletonBase<PlayerQuest>.Instance.HasQuest(questID))
			{
				Log.Warn("Invalid quest ID {0}", questID);
				ClearContent();
				return;
			}
			Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(questID);
			SetLabelQuestLevel(quest.RecommendedLv.ToString());
			SetLabelQuestName(quest.Name);
			SetLabelQuestClient(quest.Client);
			SetRewardReportItems(RewardUtil.GetQuestReward(questID));
			string questStateText = GetQuestStateText(quest);
			SetLabelQuestState(questStateText);
			SetSpriteCompleteStamp(quest.Status == QuestStatus.Completed);
			string questSummeryText = GetQuestSummeryText(questID);
			SetLabelQuestSummery(questSummeryText);
			List<StepDesc> questStepDescrition = GetQuestStepDescrition(quest);
			SetQuestStepDescItem(questStepDescrition);
		}

		private void ClearContent()
		{
			SetLabelQuestLevel(string.Empty);
			SetLabelQuestName(string.Empty);
			SetLabelQuestClient(string.Empty);
			SetLabelQuestState(string.Empty);
			SetSpriteCompleteStamp(completed: false);
			SetLabelQuestSummery(string.Empty);
			SetRewardReportItems(null);
			SetQuestStepDescItem(null);
		}

		private void SetLabelQuestLevel(string text)
		{
			_lbQuestLevel.text = text;
		}

		private void SetLabelQuestName(string text)
		{
			_lbQuestName.text = text;
		}

		private void SetLabelQuestClient(string text)
		{
			_lbQuestClient.text = text;
		}

		private void SetLabelQuestState(string text)
		{
			_lbQuestState.text = text;
		}

		private void SetSpriteCompleteStamp(bool completed)
		{
			_spCompleteStamp.gameObject.SetGoActive(completed);
		}

		private void SetLabelQuestSummery(string text)
		{
			_lbQuestSummery.text = text;
		}

		private void SetRewardReportItems(List<RRewardReport> items)
		{
			ResetRewardReportItems();
			for (int i = 0; i < items.Count; i++)
			{
				AddRewardDetailItem(items[i]);
			}
			_rewardItemGrid.Reposition();
			_rewardItemScrollView.ResetPosition();
		}

		private void ResetRewardReportItems()
		{
			if (_rewardReportItemList != null)
			{
				for (int i = 0; i < _rewardReportItemList.Count; i++)
				{
					_rewardReportItemList[i].gameObject.SetGoActive(bActive: false);
					Object.Destroy(_rewardReportItemList[i].gameObject);
				}
				_rewardReportItemList.Clear();
			}
			_rewardReportItemList = new List<UIRewardReportItem>();
		}

		private void AddRewardDetailItem(RRewardReport item)
		{
			GameObject gameObject = _rewardItemGrid.gameObject.AddChild(_rewardReportItem.gameObject);
			UIRewardReportItem component = gameObject.GetComponent<UIRewardReportItem>();
			if (component == null)
			{
				Log.Warn("Can not find component 'UIRewardReportItem' in gameobject");
				return;
			}
			gameObject.SetGoActive(bActive: true);
			component.SetInfo(item.Type, item.ID, item.Amount, 1f);
			_rewardReportItemList.Add(component);
		}

		private void SetQuestStepDescItem(List<StepDesc> stepDescList)
		{
			ResetStepDescItems();
			if (stepDescList != null)
			{
				for (int i = 0; i < stepDescList.Count; i++)
				{
					AddStepDescItems(stepDescList[i]);
				}
			}
			SetStepBackgroundHeight();
			_stepFieldScrollView.ResetPosition();
			_stepFieldTable.Reposition();
		}

		private void ResetStepDescItems()
		{
			if (_stepDescItemList != null)
			{
				for (int i = 0; i < _stepDescItemList.Count; i++)
				{
					_stepDescItemList[i].gameObject.SetGoActive(bActive: false);
					Object.Destroy(_stepDescItemList[i].gameObject);
				}
			}
			_stepDescItemList = new List<UIQuestStepDescItem>();
		}

		private void AddStepDescItems(StepDesc stepDesc)
		{
			GameObject gameObject = _stepFieldTable.gameObject.AddChild(_stepDescItem.gameObject);
			gameObject.SetGoActive(bActive: true);
			UIQuestStepDescItem component = gameObject.GetComponent<UIQuestStepDescItem>();
			if (component == null)
			{
				Log.Warn("Can not find component 'UIQuestStepDescItem' in gameobject");
				return;
			}
			component.SetDescText(stepDesc.Text, stepDesc.Color);
			_stepDescItemList.Add(component);
		}

		private void SetStepBackgroundHeight()
		{
			int num = 0;
			for (int i = 0; i < _stepDescItemList.Count; i++)
			{
				num += _stepDescItemList[i].LabelHeight;
			}
			_spStepBackground.height = num;
		}

		private R_DesignBooktabsRow GetTopLabel(R_DesignBooktabsRow row)
		{
			if (!row.IsAvailable())
			{
				return row;
			}
			if (row.Titlelevel != 1)
			{
				R_DesignBooktabsRow row2 = RTDesignUtil.BooktabsForm.GetRow(row.Belong);
				return GetTopLabel(row2);
			}
			return row;
		}

		private R_DesignBooktabsRow GetExistChildLabels(List<R_DesignBooktabsRow> rowList)
		{
			for (int i = 0; i < rowList.Count; i++)
			{
				QuestStatus status = QuestUtil.GetStatus(rowList[i].Param);
				if (status == QuestStatus.Pending || status == QuestStatus.Completed || status == QuestStatus.Failed)
				{
					return rowList[i];
				}
			}
			return default(R_DesignBooktabsRow);
		}

		private List<StepDesc> GetQuestStepDescrition(Quest quest)
		{
			List<StepDesc> list = new List<StepDesc>();
			int num = quest.CompletedStep;
			if (quest.HasPendingStep())
			{
				num++;
			}
			for (int i = 1; i < num + 1; i++)
			{
				list.Add(new StepDesc
				{
					Text = quest.GetStepDesc(i),
					Color = LabelSpriteColor.WHITE
				});
			}
			if (quest.Status != QuestStatus.Failed && quest.CompletedStep != num && QuestUtil.HasAnyQuestStepCondition(quest.Id, num))
			{
				QuestPendingStepData pendingStepData = quest.PendingStepData;
				ITriggerCondition[] stepConditionsOnCheck = QuestUtil.GetStepConditionsOnCheck(quest.Id, num, 4146);
				if (stepConditionsOnCheck != null && stepConditionsOnCheck.Length > 0)
				{
					for (int j = 0; j < stepConditionsOnCheck.Length; j++)
					{
						CheckQuestMobCondition checkQuestMobCondition = stepConditionsOnCheck[j] as CheckQuestMobCondition;
						if (checkQuestMobCondition.Count > 0)
						{
							string arg = RTDesignUtil.RoleForm.GetRow(checkQuestMobCondition.MobId).Name;
							int killedMobCount = pendingStepData.GetKilledMobCount(checkQuestMobCondition.MobId);
							int count = checkQuestMobCondition.Count;
							string text = $"{arg}  {killedMobCount}/{count}";
							list.Add(new StepDesc
							{
								Text = text,
								Color = LabelSpriteColor.WHITE
							});
						}
					}
				}
				ITriggerCondition[] stepConditionsOnCheck2 = QuestUtil.GetStepConditionsOnCheck(quest.Id, num, 4128);
				if (stepConditionsOnCheck2 != null && stepConditionsOnCheck2.Length > 0)
				{
					for (int k = 0; k < stepConditionsOnCheck2.Length; k++)
					{
						CheckItemCondition checkItemCondition = stepConditionsOnCheck2[k] as CheckItemCondition;
						if (checkItemCondition.Val > 0)
						{
							R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(checkItemCondition.ItemId);
							int num2 = ((checkItemCondition.BpType != 0) ? SingletonBase<PlayerBackpack>.Instance.GetItemCount((BackpackType)checkItemCondition.BpType, checkItemCondition.ItemId) : SingletonBase<PlayerBackpack>.Instance.GetItemCount(checkItemCondition.ItemId));
							int val = checkItemCondition.Val;
							string text2 = string.Format("{0}  {1}/{2}" + _itemSlipt + "{3}", row.ItemName, num2, val, checkItemCondition.ItemId);
							list.Add(new StepDesc
							{
								Text = text2,
								Color = LabelSpriteColor.WHITE
							});
						}
					}
				}
			}
			if (quest.Type == QuestType.Daily && quest.Status != QuestStatus.Failed && quest.Status != QuestStatus.Completed)
			{
				R_DesignTextRow row2 = RTDesignUtil.TextForm.GetRow(19995);
				list.Add(new StepDesc
				{
					Text = row2.Text,
					Color = LabelSpriteColor.DARK_RED
				});
			}
			if (quest.Status == QuestStatus.Completed || quest.Status == QuestStatus.Failed)
			{
				list.Add(new StepDesc
				{
					Text = quest.Desc,
					Color = LabelSpriteColor.WHITE
				});
			}
			return list;
		}

		private string GetQuestStateText(Quest quest)
		{
			if (quest.Status == QuestStatus.Completed)
			{
				return RTDesignUtil.TextForm.GetRow(19998).Text;
			}
			if (quest.Status == QuestStatus.Failed)
			{
				return RTDesignUtil.TextForm.GetRow(19999).Text;
			}
			if (quest.AllStepsCompleted)
			{
				return RTDesignUtil.TextForm.GetRow(19997).Text;
			}
			return null;
		}

		private string GetQuestSummeryText(int questID)
		{
			R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(questID);
			if (row.Expirable)
			{
				return string.Concat(QuestUtil.GetUtcExpiringDate(row.Id).ToLocalTime(), "\n", row.DescOnPending);
			}
			return row.DescOnPending;
		}
	}
}
