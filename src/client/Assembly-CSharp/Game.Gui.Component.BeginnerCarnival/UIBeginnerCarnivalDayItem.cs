using System;
using Game.Common;
using Game.Player.BeginnerCarnival;
using UnityEngine;

namespace Game.Gui.Component.BeginnerCarnival
{
	public class UIBeginnerCarnivalDayItem : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btnDay;

		[SerializeField]
		private UIButton _btnChest;

		[SerializeField]
		private GameObject _goNotifier;

		[SerializeField]
		private GameObject _goSelected;

		[SerializeField]
		private GameObject _goLock;

		[SerializeField]
		private GameObject _goChestClose;

		[SerializeField]
		private GameObject _goChestOpen;

		[SerializeField]
		private GameObject _goNotifierChest;

		[SerializeField]
		private UILabel _lbMainTitle;

		[SerializeField]
		private UILabel _lbSubTitle;

		private int _day;

		private int _selectingDay;

		private Action<int> _dayOnClickAction;

		private Action<int> _rewardViewAction;

		private Action<int> _rewardReceiveAction;

		private bool _isNotifierEnable;

		private bool _isNotifierChestEnable;

		public bool IsNotifierEnable => _isNotifierEnable;

		public bool IsNotifierChestEnable => _isNotifierChestEnable;

		private void Awake()
		{
			CommonUtil.SetNGUIListinerClick(_btnDay, ButtonDayOnClick);
			CommonUtil.SetNGUIListinerClick(_btnChest, ButtonChestOnClick);
		}

		public void SetInfoAndUpdate(int day, int selectingDay)
		{
			_day = day;
			_selectingDay = selectingDay;
			UpdateInfo();
		}

		public void SetDayOnClickAction(Action<int> action)
		{
			_dayOnClickAction = action;
		}

		public void SetRewardViewAction(Action<int> action)
		{
			_rewardViewAction = action;
		}

		public void SetRewardReceiveAction(Action<int> action)
		{
			_rewardReceiveAction = action;
		}

		public void Refresh()
		{
			UpdateInfo();
		}

		private void ButtonDayOnClick(GameObject go)
		{
			_dayOnClickAction(_day);
		}

		private void ButtonChestOnClick(GameObject go)
		{
			if (BeginnerCarnivalUtil.IsDayClearRewardReceivable(_day))
			{
				_rewardReceiveAction(_day);
			}
			else
			{
				_rewardViewAction(_day);
			}
		}

		private void UpdateInfo()
		{
			bool bActive = _day == _selectingDay;
			bool isNotifierEnable = BeginnerCarnivalUtil.HasAnyUnrewardInDay(_day);
			bool flag = BeginnerCarnivalUtil.IsDayClearRewardReceived(_day);
			bool isNotifierChestEnable = BeginnerCarnivalUtil.IsDayClearRewardReceivable(_day);
			BeginnerCarnivalDayInfo dayInfo = BeginnerCarnivalUtil.GetDayInfo(_day);
			_isNotifierEnable = isNotifierEnable;
			_isNotifierChestEnable = isNotifierChestEnable;
			_goNotifier.SetGoActive(_isNotifierEnable);
			_goSelected.SetGoActive(bActive);
			_goLock.SetGoActive(bActive: false);
			_goChestClose.SetGoActive(!flag);
			_goChestOpen.SetGoActive(flag);
			_goNotifierChest.SetGoActive(_isNotifierChestEnable);
			_lbMainTitle.text = dayInfo.MainTitle;
			_lbSubTitle.text = dayInfo.SubTitle;
		}
	}
}
