using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Player.Session;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelQueuing : PanelBase
	{
		[SerializeField]
		private UIButton _btnVip;

		[SerializeField]
		private UIButton _btnCancel;

		[SerializeField]
		private UILabel _lbWaitTime;

		[SerializeField]
		private UILabel _lbWaitIndex;

		private readonly float _COUNT_DOWN_PERIOD = 0.2f;

		private readonly float _CORRECT_FACTOR = 0.95f;

		private readonly int _WAIT_DATA_COUNT = 8;

		private bool _isLogIn;

		private int _waitTime;

		private int _waitIndex;

		private float _countDownTime;

		private float _countDownIndex;

		private SortedList<int, int> _waitData;

		protected override void OnPanelAwake()
		{
			Init();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				BR.GSceneMgr.CloseSysMsg();
				CancelInvoke();
				CleanCache();
			}
		}

		public void SetWaitInfo(SessionQueueEventArgs args)
		{
			QueueReplyStatus status = args.Status;
			switch (args.Status)
			{
			case QueueReplyStatus.Waiting:
			{
				int waitTime = args.WaitTime;
				if (waitTime == 0)
				{
					ShowLogInMessageAndStopInvoke();
					break;
				}
				int index = args.Index;
				AddWaitData(waitTime, index);
				_waitTime = waitTime;
				_waitIndex = index;
				if (!IsInvoking("WaitInfoCountDown"))
				{
					_countDownTime = _waitTime;
					_countDownIndex = _waitIndex;
					InvokeRepeating("WaitInfoCountDown", 0f, _COUNT_DOWN_PERIOD);
				}
				break;
			}
			case QueueReplyStatus.Ready:
				ShowLogInMessageAndStopInvoke();
				break;
			default:
				Log.Warn("Don't know how to handle queue-reply status: {0}", status);
				break;
			}
		}

		public void StopWaiting()
		{
			CancelInvoke();
		}

		public void ButtonVipOnClick()
		{
			Log.Warn("=== button vip on click, no use currently");
		}

		public void ButtonCancelOnClick()
		{
			Log.Warn("=== button cancel on click, no use currently");
		}

		private void AddWaitData(int time, int index)
		{
			if (_waitData.ContainsKey(time))
			{
				_waitData[time] = index;
				return;
			}
			if (_waitData.Count >= _WAIT_DATA_COUNT)
			{
				_waitData.RemoveAt(_waitData.Count - 1);
			}
			_waitData.Add(time, index);
		}

		private float GetIndexDecreaseRatio()
		{
			float num = 0f;
			for (int i = 0; i < _waitData.Count; i++)
			{
				num += (float)_waitData.Values[i] / (float)_waitData.Keys[i];
			}
			return num / (float)_waitData.Count * _CORRECT_FACTOR;
		}

		private void WaitInfoCountDown()
		{
			int num = (int)Math.Ceiling(_countDownTime);
			if (num <= 0)
			{
				ShowLogInMessageAndStopInvoke();
				return;
			}
			int num2 = num / 3600;
			int num3 = num / 60;
			int num4 = num % 60;
			_lbWaitTime.text = string.Format(RTDesignUtil.TextForm.GetText(1159), num2, num3, num4);
			_lbWaitIndex.text = string.Format(RTDesignUtil.TextForm.GetText(1160), (int)_countDownIndex);
			float indexDecreaseRatio = GetIndexDecreaseRatio();
			_countDownIndex -= indexDecreaseRatio * _COUNT_DOWN_PERIOD;
			if (_countDownIndex < 0f)
			{
				_countDownIndex = 0f;
			}
			_countDownTime -= _COUNT_DOWN_PERIOD;
			if (_countDownTime < 0f)
			{
				_countDownTime = 0f;
			}
		}

		private void ShowLogInMessageAndStopInvoke()
		{
			if (!_isLogIn)
			{
				_isLogIn = true;
				_lbWaitTime.text = "---";
				_lbWaitIndex.text = "---";
				CancelInvoke();
				BR.GSceneMgr.ShowAutoCloseMsg(1174, 10f, null);
			}
		}

		private void Init()
		{
			_waitData = new SortedList<int, int>();
			_isLogIn = false;
			_lbWaitTime.text = "---";
			_lbWaitIndex.text = "---";
		}

		private void CleanCache()
		{
			if (_waitData != null)
			{
				_waitData.Clear();
				_waitData = null;
			}
		}
	}
}
