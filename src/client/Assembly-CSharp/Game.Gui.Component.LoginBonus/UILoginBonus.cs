using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Gui.Component.Common.Remote;
using Game.Gui.Component.RewardReport;
using Game.Player.LoginBonus;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.LoginBonus
{
	public class UILoginBonus : MonoBehaviour
	{
		[Serializable]
		public class GroupDisplay
		{
			public int Group;

			public int TitleSpriteID;

			public bool ShowDuration;

			[Tooltip("控制是否要顯示")]
			public bool Visible;
		}

		[SerializeField]
		private UILabel _lbTotalDay;

		[SerializeField]
		private UISprite _spTitle;

		[SerializeField]
		private GameObject _goDuration;

		[SerializeField]
		private UILabel _lbDurationStart;

		[SerializeField]
		private UILabel _lbDurationEnd;

		[SerializeField]
		private UIButton _btnClose;

		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private UILoginBonusRewardItem _rewardItem;

		[SerializeField]
		private UIRemoteCtrl _uiRemoteCtrl;

		[SerializeField]
		private GroupDisplay[] _displayMethods;

		private readonly int _DEAFAULT_MAX_COUNT = 28;

		private readonly string _DATE_FORMAT = "{0}/{1}/{2} {3}:{4}";

		private int _methodIndex;

		private int _reachedDay;

		private int _rewardIndex;

		private bool _isExecuted = true;

		private List<UILoginBonusRewardItem> _rewardItemList;

		private List<R_DesignLoginBonusRow> _rewardData;

		private Action _closeAction;

		private int MaxCountPerPage
		{
			get
			{
				int maxCountPerPage = SingletonBase<PlayerLoginBonus>.Instance.GetMaxCountPerPage(_displayMethods[_methodIndex].Group);
				return (maxCountPerPage <= 0) ? _DEAFAULT_MAX_COUNT : maxCountPerPage;
			}
		}

		private void Awake()
		{
			if (RTDesignUtil.UILoginBonusDisplay.DisplayMethods != null && RTDesignUtil.UILoginBonusDisplay.DisplayMethods.Length > 0)
			{
				_displayMethods = RTDesignUtil.UILoginBonusDisplay.DisplayMethods;
			}
		}

		private void OnEnable()
		{
			Init();
		}

		private void OnDestroy()
		{
			CleanCache();
		}

		public void SetCloseOnClickAction(Action action)
		{
			_closeAction = action;
		}

		public void ShowRewardUIFromFirstMethod()
		{
			_methodIndex = 0;
			for (int i = _methodIndex; i < _displayMethods.Length; i++)
			{
				int group = _displayMethods[i].Group;
				if (SingletonBase<PlayerLoginBonus>.Instance.GroupData.ContainsKey(group))
				{
					_methodIndex = i;
					break;
				}
			}
			ShowRewardList();
		}

		public bool HasNextMethod()
		{
			return GetNextValidMethodIndex() > _methodIndex;
		}

		public void ShowNextMethod()
		{
			_methodIndex = GetNextValidMethodIndex();
			ShowRewardList();
		}

		private void ShowRewardList()
		{
			GetReachedDay();
			GetRewardData();
			SetTotalDayReached();
			SetTitleIcon();
			SetDuration();
			ResetRewardItemList();
			UILoginBonusRewardItem uILoginBonusRewardItem = null;
			int num = -1;
			for (int i = 0; i < _rewardData.Count && _rewardData[i].Day <= _reachedDay; i++)
			{
				num = i;
			}
			int num2 = num / MaxCountPerPage;
			int num3 = num2 * MaxCountPerPage;
			int num4 = (num2 + 1) * MaxCountPerPage - 1;
			if (num4 > _rewardData.Count - 1)
			{
				num4 = _rewardData.Count - 1;
			}
			int num5 = -1;
			for (int j = num3; j <= num4; j++)
			{
				GameObject gameObject = _grid.gameObject.AddChild(_rewardItem.gameObject);
				UILoginBonusRewardItem component = gameObject.GetComponent<UILoginBonusRewardItem>();
				if (component == null)
				{
					Log.Warn("Can not find component 'UILoginBonusRewardItem' in gameobject");
					return;
				}
				component.gameObject.SetGoActive(bActive: true);
				component.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonRewardOnClick;
				component.SetGotNewAnimationOnFinishedAction(ShowRewardItemDetail);
				int day = _rewardData[j].Day;
				int grade = _rewardData[j].Grade;
				bool collected = ((day <= _reachedDay) ? true : false);
				component.SetInfo(j, day, grade, collected);
				if (RewardItemNeedToPlayGotNewAnimation(day))
				{
					uILoginBonusRewardItem = component;
					_isExecuted = false;
				}
				if (_reachedDay >= day)
				{
					num5++;
				}
				_rewardItemList.Add(component);
			}
			_grid.Reposition();
			_scrollView.ResetPosition();
			SetScrollViewValue(num5);
			SetUIRemoteCtrlIndex(num5);
			if (uILoginBonusRewardItem != null)
			{
				uILoginBonusRewardItem.PlayGotNewAnimation();
			}
			SingletonBase<PlayerLoginBonus>.Instance.SendLoginBonusCheckedReq(_displayMethods[_methodIndex].Group, 0f);
		}

		private void ResetRewardItemList()
		{
			if (_rewardItemList != null)
			{
				for (int i = 0; i < _rewardItemList.Count; i++)
				{
					_rewardItemList[i].gameObject.SetGoActive(bActive: false);
					UnityEngine.Object.Destroy(_rewardItemList[i].gameObject);
				}
				_rewardItemList.Clear();
			}
			_rewardItemList = new List<UILoginBonusRewardItem>();
		}

		private bool RewardItemNeedToPlayGotNewAnimation(int day)
		{
			int group = _displayMethods[_methodIndex].Group;
			if (!SingletonBase<PlayerLoginBonus>.Instance.GroupData.ContainsKey(group))
			{
				return false;
			}
			return !SingletonBase<PlayerLoginBonus>.Instance.GroupData[group].Checked && SingletonBase<PlayerLoginBonus>.Instance.GroupData[group].RewardDay == day;
		}

		private void SetScrollViewValue(int rewardIndex)
		{
			int maxPerLine = _grid.maxPerLine;
			int num = 2;
			int num2 = rewardIndex + 1;
			int maxCountPerPage = MaxCountPerPage;
			int num3 = (int)Math.Ceiling((float)num2 / (float)maxPerLine);
			int num4 = (int)Math.Ceiling((float)maxCountPerPage / (float)maxPerLine);
			int num5 = num3 - num;
			int num6 = num4 - num;
			float value = 0f;
			if (num3 - num > 0)
			{
				value = (float)num5 / (float)num6;
			}
			_scrollView.verticalScrollBar.value = value;
		}

		private void SetUIRemoteCtrlIndex(int rewardIndex)
		{
		}

		private void GetReachedDay()
		{
			_reachedDay = SingletonBase<PlayerLoginBonus>.Instance.GetGroupDayCount(_displayMethods[_methodIndex].Group);
		}

		private void GetRewardData()
		{
			int group = _displayMethods[_methodIndex].Group;
			_rewardData = ((!RTDesignUtil.LoginBonusForm.RewardList.ContainsKey(group)) ? new List<R_DesignLoginBonusRow>() : RTDesignUtil.LoginBonusForm.RewardList[group]);
		}

		private void SetTotalDayReached()
		{
			_lbTotalDay.text = $"{_reachedDay}";
		}

		private void SetTitleIcon()
		{
			if (_displayMethods[_methodIndex].TitleSpriteID != 0)
			{
				AtlasUtil.LoadAtlas(_displayMethods[_methodIndex].TitleSpriteID, _spTitle);
			}
		}

		private void SetDuration()
		{
			int group = _displayMethods[_methodIndex].Group;
			_lbDurationStart.text = string.Empty;
			_lbDurationEnd.text = GetDateString(SingletonBase<PlayerLoginBonus>.Instance.GetGroupDurationEndDate(group));
			_goDuration.gameObject.SetGoActive(_displayMethods[_methodIndex].ShowDuration);
		}

		private string GetDateString(DateTime date)
		{
			return string.Format(_DATE_FORMAT, date.Year, date.Month.ToString("00"), date.Day.ToString("00"), date.Hour.ToString("00"), date.Minute.ToString("00"));
		}

		private void ShowRewardItemDetail(int index)
		{
			if (index >= _rewardData.Count)
			{
				Log.Warn("Unexpected reward index {0} in page {1}", index, _displayMethods[_methodIndex].Group);
			}
			else
			{
				_rewardIndex = index;
				int mail = _rewardData[index].Mail;
				Action cb = ShowNextRewardItemDetail;
				RewardUtil.ShowMailRewardContent(mail, string.Empty, ReportType.LoginBonus, cb);
			}
		}

		private void ShowNextRewardItemDetail()
		{
			if (!_isExecuted)
			{
				_isExecuted = true;
				int num = _rewardIndex + 1;
				if (num < _rewardData.Count)
				{
					int mail = _rewardData[num].Mail;
					RewardUtil.ShowMailRewardContent(mail, string.Empty, ReportType.TomorrowLoginBonus);
				}
			}
		}

		private int GetNextValidMethodIndex()
		{
			int result = 0;
			for (int i = _methodIndex + 1; i < _displayMethods.Length; i++)
			{
				int group = _displayMethods[i].Group;
				if (SingletonBase<PlayerLoginBonus>.Instance.GroupData.ContainsKey(group))
				{
					if (_displayMethods[i].Visible)
					{
						result = i;
						break;
					}
					SingletonBase<PlayerLoginBonus>.Instance.SendLoginBonusCheckedReq(group, 0f);
				}
			}
			return result;
		}

		private void ButtonCloseOnClick(GameObject go)
		{
			if (_closeAction != null)
			{
				_closeAction();
			}
		}

		private void ButtonRewardOnClick(GameObject go)
		{
			UILoginBonusRewardItem component = go.GetComponent<UILoginBonusRewardItem>();
			if (component == null)
			{
				Log.Warn("Can not find component 'UILoginBonusRewardItem' in this gameobject");
			}
			else
			{
				ShowRewardItemDetail(component.RewardIndex);
			}
		}

		private void Init()
		{
			_btnClose.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonCloseOnClick;
			_rewardItem.gameObject.SetGoActive(bActive: false);
		}

		private void CleanCache()
		{
			if (_rewardItemList != null)
			{
				_rewardItemList.Clear();
				_rewardItemList = null;
			}
			if (_rewardData != null)
			{
				_rewardData = null;
			}
			_closeAction = null;
		}
	}
}
