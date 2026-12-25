using System;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Player.LoginBonus;
using UnityEngine;

namespace Game.Gui.Component.BeginnerReward
{
	public class UIBeginnerReward : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btnClose;

		[SerializeField]
		private GameObject _7DayTipObject;

		[SerializeField]
		private UILabel _lbChar1Timer;

		[SerializeField]
		private UILabel _lbChar1Collected;

		[SerializeField]
		private GameObject _3DayTipObject;

		[SerializeField]
		private UILabel _lbChar2Timer;

		[SerializeField]
		private UILabel _lbChar2Collected;

		private Action _closeAction;

		public bool IsAllCharReceived
		{
			get
			{
				int totalDayCount = GetTotalDayCount();
				return totalDayCount >= 7 && totalDayCount >= 3;
			}
		}

		private void OnEnable()
		{
			_btnClose.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonCloseOnClick;
			AddEvent();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				RemoveEvent();
			}
		}

		public void ShowContent()
		{
			ShowChar1CountDown();
			ShowChar2CountDown();
		}

		public void SetCloseOnClickAction(Action action)
		{
			_closeAction = action;
		}

		private void ButtonCloseOnClick(GameObject go)
		{
			if (_closeAction != null)
			{
				_closeAction();
			}
		}

		private void LoginBonusDataSynced(LoginBonusEvent evt)
		{
			ShowContent();
		}

		private void ShowChar1CountDown()
		{
			int num = 7 - GetTotalDayCount();
			if (num <= 0)
			{
				_7DayTipObject.gameObject.SetGoActive(bActive: false);
				_lbChar1Collected.gameObject.SetGoActive(bActive: true);
			}
			else
			{
				_7DayTipObject.gameObject.SetGoActive(bActive: true);
				_lbChar1Collected.gameObject.SetGoActive(bActive: false);
				_lbChar1Timer.text = $"{num}";
			}
		}

		private void ShowChar2CountDown()
		{
			int num = 3 - GetTotalDayCount();
			if (num <= 0)
			{
				_3DayTipObject.gameObject.SetGoActive(bActive: false);
				_lbChar2Collected.gameObject.SetGoActive(bActive: true);
			}
			else
			{
				_3DayTipObject.gameObject.SetGoActive(bActive: true);
				_lbChar2Collected.gameObject.SetGoActive(bActive: false);
				_lbChar2Timer.text = $"{num}";
			}
		}

		private int GetTotalDayCount()
		{
			return SingletonBase<PlayerLoginBonus>.Instance.GetGroupDayCount(2);
		}

		private void AddEvent()
		{
			SingletonBase<PlayerLoginBonus>.Instance.Event.AddNotExistListener(1, LoginBonusDataSynced);
		}

		private void RemoveEvent()
		{
			SingletonBase<PlayerLoginBonus>.Instance.Event.RemoveExistListener(1, LoginBonusDataSynced);
		}
	}
}
