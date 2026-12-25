using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.BracerJournal.Common;
using Game.Gui.Component.RewardReport;
using Game.Gui.Panel;
using Game.Player.Level;
using Game.Player.LoginBonus;
using Game.Player.Quest;
using Game.Player.TrainingEvent;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIGuildQuestContent : MonoBehaviour
	{
		[SerializeField]
		private UIGuildQuestLabelsCtrl _uiGuildQuestLabelsCtrl;

		[SerializeField]
		private PanelDelegation _panelDelegation;

		[SerializeField]
		private UIObjectTables _tabel;

		[SerializeField]
		private UIScrollView _panelScrollView;

		[SerializeField]
		private GameObject _contentObj;

		[SerializeField]
		private UILabel _valueFrom;

		[SerializeField]
		private UILabel _valueLevel;

		[SerializeField]
		private UITable _valueSummeryTable;

		[SerializeField]
		private UIWidget _valueSummeryTableWidget;

		[SerializeField]
		private UILabel _valueSummeryItem;

		[SerializeField]
		private UILabel _labelQuestName;

		[SerializeField]
		private UILabel _labelTheTerm;

		[SerializeField]
		private UISlider _contentSlider;

		[SerializeField]
		private UIPlayTween _stampAccept;

		[SerializeField]
		private UIPlayTween _stampComplete;

		[SerializeField]
		private UIPlayTween _stampFail;

		[SerializeField]
		private UIRewardReportItem _rewardReportItem;

		[SerializeField]
		private UIScrollView _rewardItemScrollView;

		[SerializeField]
		private UIGrid _rewardItemGrid;

		[SerializeField]
		private UIRect _rewardItemTitle;

		[SerializeField]
		public UIPlayTween _playtween;

		private List<UIRewardReportItem> _rewardReportItemList;

		private List<GameObject> _valueSummeryItemList;

		private int traningEventId;

		private string _questLinkMark = "-##";

		private string _traningEventLinkMark = "-**";

		private void Awake()
		{
			SetBulletinQuestContent();
		}

		private void OnEnable()
		{
			SetBulletinQuestContent(SingletonBase<PlayerQuest>.Instance.LastGuildQuestID);
		}

		private void OnDisable()
		{
			ResetRewardReportItems();
			_rewardReportItemList = null;
		}

		public void SetBulletinQuestContent(int questID = -1)
		{
			SingletonBase<PlayerQuest>.Instance.LastGuildQuestID = questID;
			if (questID > 0)
			{
				if (QuestUtil.GetStatus(questID) == QuestStatus.Unstartable && !QuestUtil.IsBrowsable(questID))
				{
					_panelDelegation.ClosePaper();
					return;
				}
				if (!RTDesignUtil.QuestForm.HasRow(questID))
				{
					_panelDelegation.ClosePaper();
					return;
				}
				R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(questID);
				_uiGuildQuestLabelsCtrl.SetIsOnlyShowDailyQuest(row.Type == QuestType.Daily);
				_contentObj.SetGoActive(bActive: true);
				SetQuestName(row.Name);
				SetLabelFrom(row.Client);
				SetLabelLevel(Convert.ToString(row.RecommendedLv));
				SetLabelLevelStatus(questID);
				float num = 1f;
				if (1020001 <= row.TriggerOnReward && row.TriggerOnReward <= 1021000)
				{
					if (SingletonBase<PlayerLoginBonus>.Instance.Vip1Enable())
					{
						num += 0.5f;
					}
					if (SingletonBase<PlayerLoginBonus>.Instance.Vip2Enable())
					{
						num += 0.5f;
					}
					if (SingletonBase<PlayerLoginBonus>.Instance.Vip3Enable())
					{
						num += 1f;
					}
				}
				SetRewardReportItems(RewardUtil.GetQuestReward(questID), num, RewardReportItemType.Level);
				string summeryText = GetSummeryText(row, questID);
				string[] labelSummery = summeryText.Split('\n');
				SetLabelSummery(labelSummery);
				string labelTheTermText = GetLabelTheTermText(row);
				SetLabelTheTerm(labelTheTermText);
				if (QuestUtil.GetStatus(questID) == QuestStatus.Pending)
				{
					_stampAccept.gameObject.SetGoActive(bActive: true);
				}
				else
				{
					_stampAccept.gameObject.SetGoActive(bActive: false);
				}
				if (QuestUtil.GetStatus(questID) == QuestStatus.Failed)
				{
					_stampFail.gameObject.SetGoActive(bActive: true);
				}
				else
				{
					_stampFail.gameObject.SetGoActive(bActive: false);
				}
				ContentSliderHoming();
			}
			else
			{
				_contentObj.SetGoActive(bActive: false);
			}
			_panelScrollView.ResetPosition();
			_valueSummeryTable.Reposition();
		}

		public void ContentSliderHoming()
		{
			_tabel.Reposition();
		}

		private void SetLabelFrom(string text)
		{
			_valueFrom.text = text;
		}

		private void SetLabelLevel(string text)
		{
			_valueLevel.text = text;
		}

		private void SetRewardReportItems(List<RRewardReport> items, float amountRate, RewardReportItemType changedType)
		{
			ResetRewardReportItems();
			for (int i = 0; i < items.Count; i++)
			{
				AddRewardDetailItem(items[i], amountRate, changedType);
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
					UnityEngine.Object.Destroy(_rewardReportItemList[i].gameObject);
				}
				_rewardReportItemList.Clear();
			}
			_rewardReportItemList = new List<UIRewardReportItem>();
		}

		private void AddRewardDetailItem(RRewardReport item, float amountRate, RewardReportItemType changedType)
		{
			GameObject gameObject = _rewardItemGrid.gameObject.AddChild(_rewardReportItem.gameObject);
			UIRewardReportItem component = gameObject.GetComponent<UIRewardReportItem>();
			if (component == null)
			{
				Log.Warn("Can not find component 'UIRewardReportItem' in gameobject");
				return;
			}
			gameObject.SetGoActive(bActive: true);
			component.SetInfo(item.Type, item.ID, item.Amount, amountRate, changedType);
			_rewardReportItemList.Add(component);
		}

		private void SetLabelSummery(string[] textArray)
		{
			ResetValueSummeryItems();
			if (textArray != null)
			{
				for (int i = 0; i < textArray.Length; i++)
				{
					AddValueSummeryItems(textArray[i]);
				}
			}
		}

		private void ResetValueSummeryItems()
		{
			if (_valueSummeryItemList != null)
			{
				for (int i = 0; i < _valueSummeryItemList.Count; i++)
				{
					_valueSummeryItemList[i].SetGoActive(bActive: false);
					UISummeryItem component = _valueSummeryItemList[i].GetComponent<UISummeryItem>();
					EventDelegate eventDelegate = new EventDelegate(_uiGuildQuestLabelsCtrl, "OnClickInDistrict");
					eventDelegate.parameters[0] = new EventDelegate.Parameter(component, "partNum");
					eventDelegate.parameters[1] = new EventDelegate.Parameter(this, "_playtween");
					eventDelegate.parameters[2] = new EventDelegate.Parameter(component, "questId");
					EventDelegate.Remove(_valueSummeryItemList[i].GetComponent<UIButton>().onClick, eventDelegate);
					EventDelegate.Remove(_valueSummeryItemList[i].GetComponent<UIButton>().onClick, OnClickLaunchPanelQuickBattle);
					UnityEngine.Object.Destroy(_valueSummeryItemList[i]);
				}
			}
			_valueSummeryItemList = new List<GameObject>();
			_valueSummeryTableWidget.height = 0;
		}

		private void AddValueSummeryItems(string text)
		{
			GameObject gameObject = _valueSummeryTable.gameObject.AddChild(_valueSummeryItem.gameObject);
			gameObject.SetGoActive(bActive: true);
			UILabel component = gameObject.GetComponent<UILabel>();
			if (component == null)
			{
				Log.Warn("Can not find component 'UILabel' in gameobject");
				return;
			}
			string text2 = text;
			if (text.Contains(_questLinkMark))
			{
				string[] array = text.Split(new string[1] { _questLinkMark }, StringSplitOptions.None);
				text2 = array[0];
				if (array.Length > 1)
				{
					int num = int.Parse(array[1]);
					R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(num);
					QuestStatus status = QuestUtil.GetStatus(num);
					if (status != QuestStatus.Completed)
					{
						text2 = "[u][ff0050]" + text2 + "[/u]";
						QuestType type = row.Type;
						if (type == QuestType.Main || type == QuestType.Side)
						{
							UISummeryItem component2 = gameObject.GetComponent<UISummeryItem>();
							component2.partNum = _uiGuildQuestLabelsCtrl.showQuests.IndexOf(num);
							component2.questId = num;
							EventDelegate eventDelegate = new EventDelegate(_uiGuildQuestLabelsCtrl, "OnClickInDistrict");
							eventDelegate.parameters[0] = new EventDelegate.Parameter(component2, "partNum");
							eventDelegate.parameters[1] = new EventDelegate.Parameter(this, "_playtween");
							eventDelegate.parameters[2] = new EventDelegate.Parameter(component2, "questId");
							UIButton component3 = gameObject.GetComponent<UIButton>();
							EventDelegate.Add(component3.onClick, eventDelegate);
						}
					}
					else
					{
						text2 = "[7bf23f]" + text2;
					}
				}
			}
			else if (text.Contains(_traningEventLinkMark))
			{
				string[] array2 = text.Split(new string[1] { _traningEventLinkMark }, StringSplitOptions.None);
				text2 = array2[0];
				if (array2.Length > 1)
				{
					traningEventId = int.Parse(array2[1]);
					R_DesignTrainingEventRow row2 = RTDesignUtil.TrainingEventForm.GetRow(traningEventId);
					if (!TrainingEventUtil.IsStageCleared(row2))
					{
						text2 = "[u][ff0050]" + text2 + "[/u]";
						UIButton component4 = gameObject.GetComponent<UIButton>();
						EventDelegate.Add(component4.onClick, OnClickLaunchPanelQuickBattle);
					}
					else
					{
						text2 = "[7bf23f]" + text2;
					}
				}
			}
			component.text = text2;
			component.ResizeCollider();
			_valueSummeryTableWidget.height += component.height;
			_valueSummeryItemList.Add(gameObject);
		}

		private void OnClickLaunchPanelQuickBattle()
		{
			if (RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerTrainingEvent"))
			{
				BR.GCorePanelMgr.LaunchPanel("panel_quickbattle", PanelAnchor.Center, OnDistrictLaunchedPanelQuickBattle, PanelControlOption.ActivePanel);
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(250, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void OnDistrictLaunchedPanelQuickBattle(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelQuickBattle panelQuickBattle = resObj as PanelQuickBattle;
			panelQuickBattle.SwitchToStageItem(traningEventId);
		}

		private void SetQuestName(string text)
		{
			_labelQuestName.text = text;
		}

		private void SetLabelTheTerm(string text)
		{
			if (text != string.Empty)
			{
				_labelTheTerm.gameObject.SetGoActive(bActive: true);
				_labelTheTerm.text = text;
			}
			else
			{
				_labelTheTerm.gameObject.SetGoActive(bActive: false);
			}
		}

		private void SetLabelLevelStatus(int questId)
		{
			R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(questId);
			if (SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player).Lv < row.RecommendedLv)
			{
				_valueLevel.color = Color.red;
			}
			else
			{
				_valueLevel.color = new Color(0.1843f, 0.1019f, 0.0078f, 1f);
			}
		}

		private string GetSummeryText(R_DesignQuestRow questRow, int questId)
		{
			List<int> filterBrowsableQuests = _panelDelegation.BulletinQuestCtrl.filterBrowsableQuests;
			for (int i = 0; i < filterBrowsableQuests.Count; i++)
			{
				if (filterBrowsableQuests[i] == questId)
				{
					return "[ff0050]" + questRow.DescOnQualify;
				}
			}
			if (QuestUtil.IsInDuration(questRow.Id) && QuestUtil.GetStatus(questRow.Id) != QuestStatus.Failed)
			{
				return string.Concat("[ff0050]", QuestUtil.GetUtcExpiringDate(questRow.Id).ToLocalTime(), "[-]\n", questRow.DescOnPending);
			}
			QuestStatus status = QuestUtil.GetStatus(questId);
			if (status == QuestStatus.Failed)
			{
				return "[ff0050]" + CommonUtil.GetText(1028) + "[-]\n" + questRow.DescOnPending;
			}
			return questRow.DescOnPending;
		}

		private string GetLabelTheTermText(R_DesignQuestRow row)
		{
			if (row.Expirable)
			{
				return CommonUtil.GetText(19993);
			}
			return string.Empty;
		}
	}
}
