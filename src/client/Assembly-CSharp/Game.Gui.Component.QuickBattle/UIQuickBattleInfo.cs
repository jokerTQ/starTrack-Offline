using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common.Dropdown;
using Game.Gui.Component.RewardReport;
using Game.Gui.Component.Role;
using Game.Gui.Component.Role.Rule;
using Game.Item;
using Game.Player.Achievement;
using Game.Player.Backpack;
using Game.Player.Common;
using Game.Player.EndlessTower;
using Game.Player.Role;
using Game.Player.TrainingEvent;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.QuickBattle
{
	public class UIQuickBattleInfo : MonoBehaviour
	{
		[SerializeField]
		private GameObject _goButtonBoardAuto;

		[SerializeField]
		private GameObject _goButtonBoardNonAuto;

		[SerializeField]
		private UIButton _btnBattleNonAuto;

		[SerializeField]
		private UIButton _btnBattleAuto;

		[SerializeField]
		private UIButton _btnRush;

		[SerializeField]
		private UIButton _btnMultiRush;

		[SerializeField]
		private UILabel _lbBattle;

		[SerializeField]
		private UILabel _lbTotalBattleCount;

		[SerializeField]
		private UILabel _lbRush;

		[SerializeField]
		private UILabel _lbMultiRush;

		[SerializeField]
		private UILabel _lbRemainedRushItem;

		[SerializeField]
		private UILabel _lbName;

		[SerializeField]
		private UILabel _lbDifficulty;

		[SerializeField]
		private UILabel _lbDesc;

		[SerializeField]
		private UILabel _lbReward;

		[SerializeField]
		private UILabel _lbCount;

		[SerializeField]
		private UILabel _lbCostAP;

		[SerializeField]
		private UISprite _spElement;

		[SerializeField]
		private UISprite _consumAutoItemIcon;

		[SerializeField]
		private UISprite _consumNonAutoItemIcon;

		[SerializeField]
		private List<UIRoleIcon> _teamIconList;

		[SerializeField]
		private UILabel _lbTeamScore;

		[SerializeField]
		private List<UIRewardReportItem> _rewardReportItemList;

		[SerializeField]
		private UILabel _lbRewardTextTest;

		[SerializeField]
		private UIPlayTween _backTween;

		[SerializeField]
		private UIQuickBattleRewardList _uiQuickBattleRewardList;

		[SerializeField]
		private UIDropdown _teamSelectDrop;

		[SerializeField]
		private UIGrid _uiLabelAutoGrid;

		[SerializeField]
		private UIGrid _uiLabelNonAutoGrid;

		private readonly Color _TEAM_SCORE_COLOR_RED = Color.red;

		private readonly Color _TEAM_SCORE_COLOR_WHITE = Color.white;

		private readonly string _COUNT_UNLIMITED_TEXT = "- / -";

		private readonly int _COUNT_UNLIMITED_NUMBER = -1;

		private readonly int _TEAM_ATK_COUNT = 4;

		private Action<QuickBattleData> _battleButtonOnClickAction;

		private Action<QuickBattleData, bool> _rushButtonOnClickAction;

		private QuickBattleData _data;

		private R_DesignTrainingEventRow _teRow;

		private UISprite showTokenIcon;

		private UIGrid showTokenGrid;

		public int TeamSelect { get; set; }

		private void Awake()
		{
			if ((bool)_teamSelectDrop)
			{
				_teamSelectDrop.OnSelectCb = OnTeamSelect;
			}
		}

		private void OnEnable()
		{
			TeamSelect = SingletonBase<PlayerRole>.Instance.TeamSelect;
			AddEvent();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				if (TeamSelect != SingletonBase<PlayerRole>.Instance.TeamSelect)
				{
					SingletonBase<PlayerRole>.Instance.SelectTeam(TeamSelect);
				}
				RemoveEvent();
			}
		}

		private void OnDestroy()
		{
			_battleButtonOnClickAction = null;
			_rushButtonOnClickAction = null;
			_data = null;
		}

		public void SetInfo(QuickBattleData data)
		{
			_data = data;
			RefreshInfo();
		}

		public void SetInfo(R_DesignTrainingEventRow teRow)
		{
			_teRow = teRow;
			_data = CreateDataByDesignTraingEvent(teRow);
			BR.GPanelMgr.PushReturnEvent(Back);
			RefreshInfo();
		}

		public void SetBattleButtonOnClickAction(Action<QuickBattleData> action)
		{
			_battleButtonOnClickAction = action;
		}

		public void SetRushButtonOnClickAction(Action<QuickBattleData, bool> action)
		{
			_rushButtonOnClickAction = action;
		}

		public void Refresh()
		{
			RefreshInfo();
		}

		public int GetShowType()
		{
			if (_data != null)
			{
				return _data.SpecialShowCase;
			}
			return 0;
		}

		public void ButtonBattleOnClick()
		{
			if (_battleButtonOnClickAction != null)
			{
				if (_teRow.IsAvailable() && _teRow.ConsumItem != 0 && SingletonBase<PlayerBackpack>.Instance.GetItemCount(_teRow.ConsumItem) == 0)
				{
					ItemStruct itemStruct = RTDesignUtil.ItemForm.GetItemStruct(_teRow.ConsumItem, bClone: false);
					BR.GSceneMgr.ShowConfirmMsg(1082, null, UnitSettingOption.TextFormatParam(itemStruct.ItemName, "1"));
				}
				else
				{
					SingletonBase<PlayerRole>.Instance.SelectTeam(TeamSelect);
					_battleButtonOnClickAction(_data);
				}
			}
		}

		public void RushBattleOnClick()
		{
			if (_rushButtonOnClickAction != null)
			{
				_data.ConsumItem = _teRow.ConsumItem;
				_rushButtonOnClickAction(_data, arg2: false);
			}
		}

		public void MultiBattleOnClick()
		{
			if (_rushButtonOnClickAction != null)
			{
				_data.ConsumItem = _teRow.ConsumItem;
				_rushButtonOnClickAction(_data, arg2: true);
			}
		}

		private void SetLockedReceived(RoleEvent evt)
		{
			SetTeamMembers();
		}

		private void AvatarChangingReceived(RoleEvent evt)
		{
			SetTeamMembers();
		}

		private void RushSuccessReceived(TrainingEventEvent evt)
		{
			TrainingEventRushGiftEventArgs trainingEventRushGiftEventArgs = (TrainingEventRushGiftEventArgs)evt.EventArgs;
			if (trainingEventRushGiftEventArgs.Success)
			{
				RefreshInfo();
			}
		}

		private QuickBattleData CreateDataByDesignTraingEvent(R_DesignTrainingEventRow teRow)
		{
			QuickBattleData quickBattleData = new QuickBattleData();
			quickBattleData.AP = teRow.AP;
			quickBattleData.Attribute = teRow.Attribute;
			quickBattleData.BattleScore = teRow.BattleScore;
			quickBattleData.DailyTimes = teRow.DailyTimes;
			quickBattleData.Name = teRow.Name;
			quickBattleData.Description = teRow.Description;
			quickBattleData.Difficulty = teRow.Difficulty;
			quickBattleData.Id = teRow.Id;
			quickBattleData.Quest = teRow.Quest;
			quickBattleData.RewardReportItemList = teRow.RewardReportItemList;
			quickBattleData.RewardTextID = teRow.RewardTextID;
			int textId = 2808;
			for (int i = 0; i < teRow.RewardReportItemList.Count; i++)
			{
				if (teRow.RewardReportItemList[i].Type == RewardReportItemType.Level)
				{
					textId = 2807;
					break;
				}
			}
			quickBattleData.StartBattleText = CommonUtil.GetText(textId);
			quickBattleData.RatingAchvs = new List<int>(teRow.StageAchv);
			quickBattleData.RushGift = teRow.RushGift;
			quickBattleData.CloseRush = teRow.CloseRush;
			return quickBattleData;
		}

		private void RefreshInfo()
		{
			if (_data != null)
			{
				if (_data.SpecialShowCase == 2)
				{
					_teamSelectDrop.gameObject.SetGoActive(bActive: false);
				}
				else
				{
					_teamSelectDrop.gameObject.SetGoActive(bActive: true);
				}
				SetQuestNameAndDescriptionLabel();
				SetElementIcon();
				SetDifficultyLabel();
				SetRewardInfo();
				SetCountLabel();
				SetCostAPLabel();
				SetBattleButtonLabel();
				SetTotalBattleCount();
				SetButtonBoardDisplay();
				SetBattleAutoButton();
				SetRushButton();
				SetRemainedRushItemLabel();
				SetTeamMembers();
				SetTeamScore();
				SetConsumItemIcon(showTokenIcon, showTokenGrid);
				SetBattleNonAutoButton();
			}
		}

		private void SetTotalBattleCount()
		{
			if (!(_lbTotalBattleCount == null))
			{
				_lbTotalBattleCount.text = ((_data.TotalBattleCount != 0) ? _data.TotalBattleCount.ToString() : "-");
			}
		}

		private void SetQuestNameAndDescriptionLabel()
		{
			_lbName.text = _data.Name;
			_lbDesc.text = _data.Description;
		}

		private void SetElementIcon()
		{
			CommonUtil.SetElementSprite(_spElement, (ElementType)_data.Attribute);
		}

		private void SetDifficultyLabel()
		{
			int num = 0;
			int num2 = 0;
			string empty = string.Empty;
			if (_data.Difficulty != -1)
			{
				num = _data.Difficulty;
				num2 = _data.BattleScore;
				string difficultyName = GetDifficultyName(num);
				empty = GetRecommendBattleScoreText(num2);
				_lbDifficulty.text = $"{difficultyName} {empty}";
			}
			else
			{
				empty = _data.BattleScore.ToString();
				_lbDifficulty.text = string.Format(CommonUtil.GetText(2809), empty);
			}
		}

		private void SetRewardInfo()
		{
			for (int i = 0; i < _rewardReportItemList.Count; i++)
			{
				_rewardReportItemList[i].gameObject.SetGoActive(bActive: false);
			}
			for (int j = 0; j < _rewardReportItemList.Count; j++)
			{
				if (j >= _data.RewardReportItemList.Count)
				{
					Log.Warn("Count of reward is greater than game object with component 'UIRewardReportItem' in info page");
					continue;
				}
				_rewardReportItemList[j].gameObject.SetGoActive(bActive: true);
				RRewardReport rRewardReport = _data.RewardReportItemList[j];
				_rewardReportItemList[j].SetInfo(rRewardReport.Type, rRewardReport.ID, rRewardReport.Amount, 1f);
			}
			_uiQuickBattleRewardList.ShowListData(_data);
			if (_lbRewardTextTest != null)
			{
				_lbRewardTextTest.gameObject.SetGoActive(_data.RewardTextID != 0);
				if (_data.RewardTextID != 0)
				{
					_lbRewardTextTest.text = CommonUtil.GetText(_data.RewardTextID);
				}
			}
		}

		private void SetCountLabel()
		{
			if (!(_lbCount == null))
			{
				int dailyTimes = _data.DailyTimes;
				string text = _COUNT_UNLIMITED_TEXT;
				if (dailyTimes != _COUNT_UNLIMITED_NUMBER)
				{
					int trainingRemainCount = GetTrainingRemainCount(_data.Id, dailyTimes);
					text = string.Format(CommonUtil.GetText(2805), trainingRemainCount, dailyTimes);
				}
				_lbCount.text = text;
			}
		}

		private void SetCostAPLabel()
		{
			if (!(_lbCostAP == null))
			{
				_lbCostAP.gameObject.SetGoActive(_data.AP > 0);
				_lbCostAP.text = $"{_data.AP}";
			}
		}

		private void SetBattleButtonLabel()
		{
			_lbBattle.text = _data.StartBattleText;
		}

		private void SetButtonBoardDisplay()
		{
			bool flag = _data.RushGift != 0 && !_data.CloseRush;
			if (flag)
			{
				showTokenGrid = _uiLabelAutoGrid;
				showTokenIcon = _consumAutoItemIcon;
			}
			else
			{
				showTokenGrid = _uiLabelNonAutoGrid;
				showTokenIcon = _consumNonAutoItemIcon;
			}
			if (_goButtonBoardAuto != null)
			{
				_goButtonBoardAuto.SetGoActive(flag);
			}
			if (_goButtonBoardNonAuto != null)
			{
				_goButtonBoardNonAuto.SetGoActive(!flag);
			}
		}

		private void SetBattleNonAutoButton()
		{
			if (!(_btnBattleNonAuto == null))
			{
				if ((_lbTeamScore != null && int.Parse(_lbTeamScore.text) <= 0) || _teamIconList[0].UIRole == null || _teamIconList[0].UIRole.Role == null)
				{
					_btnBattleNonAuto.isEnabled = false;
				}
				else
				{
					_btnBattleNonAuto.isEnabled = true;
				}
			}
		}

		private void SetBattleAutoButton()
		{
			if (!(_btnBattleAuto == null))
			{
				int dailyTimes = _data.DailyTimes;
				int num = ((dailyTimes != _COUNT_UNLIMITED_NUMBER) ? GetTrainingRemainCount(_data.Id, dailyTimes) : 0);
				bool isEnabled = dailyTimes == _COUNT_UNLIMITED_NUMBER || num > 0;
				_btnBattleAuto.isEnabled = isEnabled;
			}
		}

		private void SetRushButton()
		{
			if (_btnRush == null && _btnMultiRush == null)
			{
				return;
			}
			int num = 1;
			int num2 = 2;
			int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(98);
			int num3 = itemCount / 1;
			bool flag = true;
			bool flag2 = true;
			int dailyTimes = _data.DailyTimes;
			if (dailyTimes != _COUNT_UNLIMITED_NUMBER)
			{
				int trainingRemainCount = GetTrainingRemainCount(_data.Id, dailyTimes);
				int num4 = Math.Min(trainingRemainCount, num3);
				flag = num4 >= num;
				flag2 = num4 >= num2;
				if (flag2)
				{
					num2 = num4;
					if (num2 > 10)
					{
						num2 = 10;
					}
				}
			}
			else
			{
				flag = num3 >= num;
				flag2 = num3 >= num2;
				if (flag2)
				{
					num2 = num3;
					if (num2 > 10)
					{
						num2 = 10;
					}
				}
			}
			bool flag3 = true;
			for (int i = 0; i < _data.RatingAchvs.Count; i++)
			{
				int num5 = _data.RatingAchvs[i];
				if (num5 == 0 || !SingletonBase<PlayerAchievement>.Instance.IsAchieved(num5))
				{
					flag3 = false;
					break;
				}
			}
			_data.NormalRushExecuteCount = num;
			_data.MultiRushExecuteCount = num2;
			if (_btnRush != null)
			{
				_btnRush.isEnabled = flag3 && flag;
			}
			if (_btnMultiRush != null)
			{
				_btnMultiRush.isEnabled = flag3 && flag2;
			}
			if (_lbRush != null)
			{
				_lbRush.text = string.Format(CommonUtil.GetText(2001314), num);
			}
			if (_lbMultiRush != null)
			{
				_lbMultiRush.text = string.Format(CommonUtil.GetText(2001314), num2);
			}
		}

		private void SetRemainedRushItemLabel()
		{
			if (!(_lbRemainedRushItem == null))
			{
				string arg = string.Empty;
				if (RTDesignUtil.ItemForm.HasRow(98))
				{
					arg = RTDesignUtil.ItemForm.GetRow(98).ItemName2;
				}
				else
				{
					Log.Warn("Invalid item ID {0}", 98);
				}
				int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(98);
				_lbRemainedRushItem.text = $"[c][CCFF33]{arg}[-][/c] x {itemCount}";
			}
		}

		private void SetTeamMembers()
		{
			if ((bool)_teamSelectDrop)
			{
				_teamSelectDrop.ID = TeamSelect;
			}
			List<RoleData> list = new List<RoleData>();
			if (_data.SpecialShowCase == 2)
			{
				list = SingletonBase<PlayerEndlessTower>.Instance.GetTeamRoles();
			}
			else
			{
				List<RoleData>[] teamRoles = SingletonBase<PlayerRole>.Instance.GetTeamRoles(TeamSelect);
				for (int i = 0; i < teamRoles.Length; i++)
				{
					for (int j = 0; j < teamRoles[i].Count; j++)
					{
						list.Add(teamRoles[i][j]);
					}
				}
			}
			EditTeamRule editTeamRule = new EditTeamRule();
			for (int k = 0; k < _teamIconList.Count; k++)
			{
				RoleData roledata = ((k >= list.Count) ? null : list[k]);
				UIRoleData uIRoleDataForTeam = editTeamRule.GetUIRoleDataForTeam(roledata);
				if (k < _TEAM_ATK_COUNT)
				{
					int num = k + _TEAM_ATK_COUNT;
					RoleData supRoleData = ((num >= list.Count) ? null : list[num]);
					RoleUtil.CalculateAndSetSupAddValue(uIRoleDataForTeam.Role, supRoleData);
				}
				_teamIconList[k].SetData(uIRoleDataForTeam);
			}
		}

		private void SetTeamScore()
		{
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < _teamIconList.Count; i++)
			{
				if (_teamIconList[i].UIRole != null && _teamIconList[i].UIRole.Role != null)
				{
					list.Add(_teamIconList[i].UIRole.Role);
				}
			}
			int dummyTeamScore = RoleUtil.GetDummyTeamScore(list);
			if (_lbTeamScore != null)
			{
				_lbTeamScore.text = $"{dummyTeamScore}";
				_lbTeamScore.color = ((dummyTeamScore < _data.BattleScore) ? _TEAM_SCORE_COLOR_RED : _TEAM_SCORE_COLOR_WHITE);
			}
		}

		private void SetConsumItemIcon(UISprite iconSprite, UIGrid iconGrid)
		{
			if (_teRow.IsAvailable())
			{
				if (_teRow.ConsumItem != 0)
				{
					iconSprite.gameObject.SetGoActive(bActive: true);
					ItemStruct itemStruct = RTDesignUtil.ItemForm.GetItemStruct(_teRow.ConsumItem, bClone: false);
					AtlasUtil.LoadAtlas(itemStruct.Icon, iconSprite);
				}
				else
				{
					iconSprite.gameObject.SetGoActive(bActive: false);
				}
				iconGrid.Reposition();
			}
		}

		private string GetDifficultyName(int difficulty)
		{
			int textId = 0;
			switch (difficulty)
			{
			case 0:
				textId = 2802;
				break;
			case 1:
				textId = 2803;
				break;
			case 2:
				textId = 2804;
				break;
			default:
				Log.Warn("Unknown difficulty {0}", difficulty);
				break;
			}
			return CommonUtil.GetText(textId);
		}

		private string GetRecommendBattleScoreText(int score)
		{
			return string.Format(CommonUtil.GetText(2806), score);
		}

		private int GetTrainingRemainCount(int trainingID, int maxCount)
		{
			int num = 0;
			if (SingletonBase<PlayerTrainingEvent>.Instance.EntranceData.ContainsKey(trainingID))
			{
				num = SingletonBase<PlayerTrainingEvent>.Instance.EntranceData[trainingID];
			}
			return maxCount - num;
		}

		private void AddEvent()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(11, SetLockedReceived);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(19, AvatarChangingReceived);
			SingletonBase<PlayerTrainingEvent>.Instance.Event.AddNotExistListener(4, RushSuccessReceived);
		}

		private void RemoveEvent()
		{
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(11, SetLockedReceived);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(19, AvatarChangingReceived);
			SingletonBase<PlayerTrainingEvent>.Instance.Event.RemoveExistListener(4, RushSuccessReceived);
		}

		private void Back()
		{
			_backTween.Play(forward: true);
		}

		private void OnTeamSelect(int teamIndex)
		{
			TeamSelect = teamIndex;
			SetTeamMembers();
			SetTeamScore();
			SingletonBase<PlayerRole>.Instance.SelectTeam(teamIndex);
		}
	}
}
