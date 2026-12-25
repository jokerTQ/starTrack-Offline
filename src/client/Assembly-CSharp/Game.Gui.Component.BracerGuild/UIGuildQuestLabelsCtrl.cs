using System;
using System.Collections.Generic;
using Game.Avg;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Design;
using Game.Gui.Component.BracerGuild.Record;
using Game.Gui.Panel;
using Game.Gui.UIBasse;
using Game.Player.Exploration;
using Game.Player.Quest;
using Game.Player.Trigger;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIGuildQuestLabelsCtrl : UICustomListBase
	{
		public enum LinkFormType
		{
			Null,
			District,
			World,
			QuickBattle
		}

		[SerializeField]
		private PanelDelegation _panelDelegation;

		[SerializeField]
		private bool _isOnlyShowDailyQuest;

		public UIPlayTween playTween;

		public List<int> showQuests = new List<int>();

		public List<int> startableQuests = new List<int>();

		public List<int> browsableQuests;

		public List<int> filterBrowsableQuests;

		public GameObject _closeBtn;

		[SerializeField]
		private UILabel _questListTitle;

		private UIGuildRecordQuestStatus _recordNewStatus = new UIGuildRecordQuestStatus();

		private ExplorationType _nowLocation = ExplorationType.District;

		private int _miGuideActIdx;

		private int _miQuickBattleEveID;

		public void Reorganization()
		{
			GetQuestStartable();
			InitBulletinQuest();
		}

		public bool HasAnyUnreadQuest()
		{
			List<int> questReadList = _recordNewStatus.GetQuestReadList();
			for (int i = 0; i < startableQuests.Count; i++)
			{
				int item = startableQuests[i];
				if (!questReadList.Contains(item))
				{
					return true;
				}
			}
			return false;
		}

		public void SetStartableQuests(List<int> quests)
		{
			startableQuests = quests;
		}

		public void SetBrowsableQuests(List<int> quests)
		{
			browsableQuests = quests;
		}

		public void SetLocation(ExplorationType type)
		{
			_nowLocation = type;
		}

		public void UpdateContent()
		{
			if (startableQuests.Count == 0 || browsableQuests.Count == 0)
			{
				GetQuestStartable();
			}
			InitBulletinQuest();
			playTween.Play(forward: true);
			_panelDelegation.BulletinQuestContent.SetBulletinQuestContent(SingletonBase<PlayerQuest>.Instance.LastGuildQuestID);
			scrollView.ResetPosition();
			grid.Reposition();
		}

		private void Awake()
		{
			_panelDelegation = GetComponentInParent<PanelDelegation>();
		}

		private void Start()
		{
		}

		private void OnEnable()
		{
			UpdateContent();
		}

		private void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			_recordNewStatus = null;
			base.OnDestroy();
		}

		protected unsafe override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			scrollViewItem.name = Convert.ToString(idx);
			R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(showQuests[idx]);
			UIGuildQuestLabelsPart component = scrollViewItem.GetComponent<UIGuildQuestLabelsPart>();
			Color textColor = GetTextColor(row.Id);
			string questStatusIconName = GetQuestStatusIconName(row.Id);
			component.gameObject.SetGoActive(bActive: true);
			component.Status.text = GetQuestStatusText(row.Id);
			component.Steps.text = GetQuestSteps(row.Id);
			component.SetLableIcon(questStatusIconName);
			component.SetQuestLabelText(row.Name, textColor);
			string questTypeName = GetQuestTypeName(row.Type);
			component.SetQuestTypeText(questTypeName, textColor);
			component.UpdateBrowsableQuestColor(GetUpdateBrowsableQuset(row.Id));
			component.DoClick = new UIGuildQuestLabelsPart.OnClick((label, tween) => OnClickInDistrict(label, tween));
			component.Guide = CBGuideAction;
			QuestStatus status = QuestUtil.GetStatus(row.Id);
			if (status == QuestStatus.Pending)
			{
				component.EnableBtnGuide();
			}
			else
			{
				component.DisableBtnGuide();
			}
		}

		public void InitBulletinQuest(bool repositionScrollView = true)
		{
			showQuests.Clear();
			int num = 0;
			int num2 = 0;
			Dictionary<QuestType, List<int>> dictionary = new Dictionary<QuestType, List<int>>();
			filterBrowsableQuests = new List<int>();
			for (int i = 0; i < browsableQuests.Count; i++)
			{
				bool flag = true;
				for (int j = 0; j < startableQuests.Count; j++)
				{
					if (startableQuests[j] == browsableQuests[i])
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					filterBrowsableQuests.Add(browsableQuests[i]);
				}
			}
			for (int k = 0; k < filterBrowsableQuests.Count; k++)
			{
				R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(filterBrowsableQuests[k]);
				if (RTDesignUtil.SystemSwitcherForm.IsQuestCaseOn((int)row.Type))
				{
					if (dictionary.ContainsKey(row.Type))
					{
						dictionary[row.Type].Add(row.Id);
						continue;
					}
					List<int> list = new List<int>();
					list.Add(row.Id);
					dictionary.Add(row.Type, list);
				}
			}
			int num3 = 0;
			int num4 = 0;
			for (int l = 0; l < startableQuests.Count; l++)
			{
				R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(startableQuests[l]);
				if (RTDesignUtil.SystemSwitcherForm.IsQuestCaseOn((int)row.Type))
				{
					if (dictionary.ContainsKey(row.Type))
					{
						dictionary[row.Type].Add(row.Id);
					}
					else
					{
						List<int> list2 = new List<int>();
						list2.Add(row.Id);
						dictionary.Add(row.Type, list2);
					}
					if (row.Type == QuestType.Daily)
					{
						num4++;
					}
					else
					{
						num3++;
					}
				}
			}
			foreach (Quest item in SingletonBase<PlayerQuest>.Instance.IterateQuests())
			{
				if ((item.Status != QuestStatus.Pending && item.Status != QuestStatus.Failed) || !RTDesignUtil.SystemSwitcherForm.IsQuestCaseOn((int)item.Type))
				{
					continue;
				}
				if (dictionary.ContainsKey(item.Type))
				{
					dictionary[item.Type].Add(item.Id);
				}
				else
				{
					List<int> list3 = new List<int>();
					list3.Add(item.Id);
					dictionary.Add(item.Type, list3);
				}
				if (item.AllStepsCompleted)
				{
					if (item.Type == QuestType.Side || item.Type == QuestType.Main)
					{
						num2++;
					}
					else if (item.Type == QuestType.Daily)
					{
						num++;
					}
				}
			}
			if (_isOnlyShowDailyQuest)
			{
				SetQuestsNumber(dictionary, QuestType.Daily);
				if (_questListTitle != null)
				{
					_questListTitle.text = CommonUtil.GetText(229);
				}
			}
			else
			{
				SetQuestsNumber(dictionary, QuestType.Main);
				SetQuestsNumber(dictionary, QuestType.Side);
				SetQuestsNumber(dictionary, QuestType.Kizuna);
				SetQuestsNumber(dictionary, QuestType.Event);
				if (_questListTitle != null)
				{
					_questListTitle.text = CommonUtil.GetText(228);
				}
			}
			ShowData(showQuests.Count, 8);
			_panelDelegation.SetStartableNormalQuestNum(num2 + num3);
			_panelDelegation.SetStartableDailyQuestNum(num + num4);
		}

		public void SetIsOnlyShowDailyQuest(bool isOnlyShowDailyQuest)
		{
			if (_isOnlyShowDailyQuest != isOnlyShowDailyQuest)
			{
				_isOnlyShowDailyQuest = isOnlyShowDailyQuest;
				InitBulletinQuest();
			}
			scrollView.ResetPosition();
			grid.Reposition();
		}

		private void CBGuideAction(int index)
		{
			_miGuideActIdx = index;
			SingletonBase<PanelManager>.Instance.LaunchPanel("panel_bracer_journal", PanelAnchor.Center, OnLaunchedPanelJournal, PanelControlOption.ActivePanel);
		}

		private void OnLaunchedPanelJournal(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelJournal panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelJournal>();
			panel.ShowQuestContent(showQuests[_miGuideActIdx]);
		}

		private Color GetTextColor(int questID)
		{
			QuestStatus status = QuestUtil.GetStatus(questID);
			Color result = GuildQuest.DARK_RED_COLOR;
			switch (status)
			{
			case QuestStatus.Failed:
				result = GuildQuest.RED_COLOR;
				break;
			case QuestStatus.Pending:
			{
				result = GuildQuest.BLUE_COLOR;
				Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(questID);
				if (quest.AllStepsCompleted)
				{
					result = GuildQuest.GREEN_COLOR;
				}
				break;
			}
			}
			return result;
		}

		private string GetQuestSteps(int questID)
		{
			QuestStatus status = QuestUtil.GetStatus(questID);
			string result = "???";
			if (status == QuestStatus.Pending)
			{
				Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(questID);
				result = $"{quest.CompletedStep}/{quest.StepCount}";
			}
			return result;
		}

		private string GetQuestStatusText(int questID)
		{
			QuestStatus status = QuestUtil.GetStatus(questID);
			string result = "None";
			switch (status)
			{
			case QuestStatus.Failed:
				result = RTDesignUtil.TextForm.GetText(2985);
				break;
			case QuestStatus.Pending:
			{
				Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(questID);
				result = ((!quest.AllStepsCompleted) ? RTDesignUtil.TextForm.GetText(2983) : RTDesignUtil.TextForm.GetText(2984));
				break;
			}
			case QuestStatus.Startable:
				result = RTDesignUtil.TextForm.GetText(2982);
				break;
			case QuestStatus.Unstartable:
				result = RTDesignUtil.TextForm.GetText(2981);
				break;
			}
			return result;
		}

		private string GetQuestStatusIconName(int questID)
		{
			QuestStatus status = QuestUtil.GetStatus(questID);
			string result = "None";
			switch (status)
			{
			case QuestStatus.Failed:
				result = "ui_quest_state_failed";
				break;
			case QuestStatus.Pending:
			{
				Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(questID);
				result = ((!quest.AllStepsCompleted) ? "ui_quest_state_underway" : "ui_quest_state_completed");
				break;
			}
			case QuestStatus.Startable:
				result = "ui_quest_state_enabled";
				break;
			case QuestStatus.Unstartable:
				result = "ui_quest_state_disabled";
				break;
			}
			return result;
		}

		private string GetQuestTypeName(QuestType typeQuest)
		{
			int typeNumber = QuestTypeNumber.GetTypeNumber(typeQuest);
			if (typeNumber > 0)
			{
				return CommonUtil.GetText(typeNumber);
			}
			return string.Empty;
		}

		private bool GetUpdateBrowsableQuset(int questID)
		{
			for (int i = 0; i < filterBrowsableQuests.Count; i++)
			{
				if (filterBrowsableQuests[i] == questID)
				{
					return true;
				}
			}
			return false;
		}

		public void GetQuestStartable()
		{
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			Dictionary<int, bool> cityList = SingletonBase<PlayerExploration>.Instance.CityList;
			foreach (int key in cityList.Keys)
			{
				if (!cityList[key] || !RTDesignUtil.DistrictEventForm.CityQuestList.ContainsKey(key))
				{
					continue;
				}
				foreach (int key2 in RTDesignUtil.DistrictEventForm.CityQuestList[key].Keys)
				{
					QuestStatus status = QuestUtil.GetStatus(key2);
					R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(key2);
					if (status == QuestStatus.Startable && list.IndexOf(key2) == -1 && (row.Type == QuestType.Daily || row.Type == QuestType.Side || row.Type == QuestType.Main))
					{
						list.Add(key2);
					}
					else if (QuestUtil.IsBrowsable(key2) && status != QuestStatus.Completed && status != QuestStatus.Pending && status != QuestStatus.Failed && list2.IndexOf(key2) == -1)
					{
						list2.Add(key2);
					}
				}
			}
			SetStartableQuests(list);
			SetBrowsableQuests(list2);
		}

		private static int questComparer(int x, int y)
		{
			return x.CompareTo(y);
		}

		private void SetQuestsNumber(Dictionary<QuestType, List<int>> questClassify, QuestType questType)
		{
			if (!questClassify.ContainsKey(questType))
			{
				return;
			}
			List<int> list = questClassify[questType];
			list.Sort(questComparer);
			for (int i = 0; i < list.Count; i++)
			{
				if (showQuests.IndexOf(list[i]) == -1)
				{
					showQuests.Add(list[i]);
				}
			}
		}

		public void OnClickInDistrict(int PartNumber, UIPlayTween playtween, int questId = -1)
		{
			if (PartNumber < 0)
			{
				SetIsOnlyShowDailyQuest(isOnlyShowDailyQuest: false);
				if (questId > 0)
				{
					PartNumber = showQuests.IndexOf(questId);
				}
			}
			int num = showQuests[PartNumber];
			bool flag = true;
			int key = 0;
			_panelDelegation.BulletinQuestButton.HideAllStamp();
			if (SingletonBase<PlayerQuest>.Instance.HasQuest(num))
			{
				Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(num);
				flag = quest.AllStepsCompleted;
				key = ((!quest.HasPendingStep()) ? quest.CompletedStep : quest.PendingStep);
			}
			if (QuestUtil.GetStatus(num) == QuestStatus.Pending && !flag)
			{
				_panelDelegation.TweenClose.Play(forward: true);
				if (!RTDesignUtil.QuestGuideForm.QuestLookUp.ContainsKey(num))
				{
					Log.Error("guide form no this quest id {0}", num);
					return;
				}
				LinkFormType formType = (LinkFormType)RTDesignUtil.QuestGuideForm.QuestLookUp[num][key].FormType;
				int eventID = RTDesignUtil.QuestGuideForm.QuestLookUp[num][key].EventID;
				int action = RTDesignUtil.QuestGuideForm.QuestLookUp[num][key].Action;
				if (action != 0)
				{
					SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(action);
				}
				switch (formType)
				{
				case LinkFormType.District:
					if (RTDesignUtil.DistrictEventForm.HasRow(eventID))
					{
						R_DesignDistrictEventRow row2 = RTDesignUtil.DistrictEventForm.GetRow(eventID);
						if (row2.CityID != SingletonBase<PlayerExploration>.Instance.LastCityID || _nowLocation == ExplorationType.WorldMap)
						{
							eventID = 0;
							int[] args2 = new int[1] { row2.CityID };
							string cityNameString2 = RTDesignUtil.ExplorationCityForm.CityLookup[row2.CityID].CityNameString;
							string mapNameString2 = RTDesignUtil.ExplorationCityForm.CityLookup[row2.CityID].MapNameString;
							SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(2998, CBSwitchCity, null, UnitSettingOption.TextFormatParam(mapNameString2 + string.Empty + cityNameString2), new ParamUnitSettingOption<int>("city_id", args2));
						}
						else
						{
							PanelDistrictMap panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelDistrictMap>();
							panel.Event.Dispatch(5, new PanelDistrictMapEvent(row2.DistrictID, row2.NpcID));
						}
					}
					else
					{
						Log.Error("no this district event id {0} in district event form by guide form search", eventID);
					}
					break;
				case LinkFormType.World:
					if (RTDesignUtil.WorldEventForm.HasRow(eventID))
					{
						R_DesignWorldEventRow row = RTDesignUtil.WorldEventForm.GetRow(eventID);
						if (row.MapID != SingletonBase<PlayerExploration>.Instance.LastMapID || _nowLocation == ExplorationType.District)
						{
							int[] args = new int[1] { row.MapID };
							string cityNameString = RTDesignUtil.ExplorationCityForm.CityLookup[row.StoryPoint].CityNameString;
							string mapNameString = RTDesignUtil.ExplorationCityForm.CityLookup[row.StoryPoint].MapNameString;
							SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(2998, CBSwitchMap, null, UnitSettingOption.TextFormatParam(mapNameString + string.Empty + cityNameString), new ParamUnitSettingOption<int>("map_id", args));
						}
						else
						{
							_panelDelegation.Event.Dispatch(2, new BGQuestMainEvent(row.StoryPoint));
						}
					}
					else
					{
						Log.Error("no this world event id {0} in district event form by guide form search", eventID);
					}
					break;
				case LinkFormType.QuickBattle:
					if (RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerTrainingEvent"))
					{
						_miQuickBattleEveID = eventID;
						BR.GCorePanelMgr.LaunchPanel("panel_quickbattle", PanelAnchor.Center, OnDistrictLaunchedPanelQuickBattle, PanelControlOption.ActivePanel);
					}
					else
					{
						BR.GSceneMgr.ShowConfirmMsg(250, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					}
					break;
				}
			}
			else
			{
				playtween.Play(forward: true);
				List<int> questReadList = _recordNewStatus.GetQuestReadList();
				if (!questReadList.Contains(num) && startableQuests.Contains(num))
				{
					TriggerAvg(num);
					_recordNewStatus.SetQuestBeRead(num);
				}
				_panelDelegation.BulletinQuestContent.SetBulletinQuestContent(num);
				_panelDelegation.BulletinQuestButton.ChangeButtonDeploy(num);
			}
		}

		private void OnDistrictLaunchedPanelQuickBattle(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelQuickBattle panelQuickBattle = resObj as PanelQuickBattle;
			panelQuickBattle.SwitchToStageItem(_miQuickBattleEveID);
		}

		private void CBSwitchCity(UnitSettingOption[] option)
		{
			ParamUnitSettingOption<int> paramUnitSettingOption = UnitSettingOption.FindOption(option, "city_id") as ParamUnitSettingOption<int>;
			SingletonBase<PlayerExploration>.Instance.SwitchCity(paramUnitSettingOption.paramLists[0]);
		}

		private void CBSwitchMap(UnitSettingOption[] option)
		{
			ParamUnitSettingOption<int> paramUnitSettingOption = UnitSettingOption.FindOption(option, "map_id") as ParamUnitSettingOption<int>;
			SingletonBase<PlayerExploration>.Instance.SwitchMap(paramUnitSettingOption.paramLists[0]);
		}

		private void TriggerAvg(int questID)
		{
			R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(questID);
			if (row.HasAvgOnIntro())
			{
				_panelDelegation.SceneExploration.AvgCtrl.Play(new AvgPlayCmd(row.AvgOnIntro));
			}
		}
	}
}
