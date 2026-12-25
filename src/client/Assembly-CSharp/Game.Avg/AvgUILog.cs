using System.Collections.Generic;
using Game.Avg.Event;
using Game.Core.Event;
using Game.Gui.UIBasse;
using UnityEngine;

namespace Game.Avg
{
	public sealed class AvgUILog : UICustomListBase
	{
		public const int AVG_LOG_COUNT = 6;

		[SerializeField]
		[Header("Button")]
		public UIButton _avgLogBtn;

		[SerializeField]
		private UIButton _returnBtn;

		[SerializeField]
		[Header("UI")]
		private GameObject _avgLogUI;

		private EventDispatcher<AvgUILogEvent> _event;

		private bool _initDone;

		private List<AvgLogData> _avgLogData;

		public EventDispatcher<AvgUILogEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<AvgUILogEvent>();
				}
				return _event;
			}
		}

		private void OnEnable()
		{
			if ((bool)_avgLogBtn)
			{
				EventDelegate.Add(_avgLogBtn.onClick, OnAvgLogBtnClick);
			}
			if ((bool)_returnBtn)
			{
				EventDelegate.Add(_returnBtn.onClick, OnReturnBtnClick);
			}
			LogDetailOpen(val: false);
		}

		private void OnCreate()
		{
			_avgLogData = new List<AvgLogData>();
		}

		private void OnDisable()
		{
			if ((bool)_avgLogBtn)
			{
				EventDelegate.Remove(_avgLogBtn.onClick, OnAvgLogBtnClick);
			}
			if ((bool)_returnBtn)
			{
				EventDelegate.Remove(_returnBtn.onClick, OnReturnBtnClick);
			}
		}

		protected override void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			base.OnDestroy();
		}

		private void LogDetailOpen(bool val)
		{
			if ((bool)_avgLogBtn)
			{
				_avgLogBtn.gameObject.SetGoActive(!val);
			}
			ShowData((_avgLogData != null) ? _avgLogData.Count : 0, 6);
			_avgLogUI.SetGoActive(val);
			grid.Reposition();
			scrollView.ResetPosition();
		}

		public void AddLog(string name, string dialogue)
		{
			if (!string.IsNullOrEmpty(name) || !string.IsNullOrEmpty(dialogue))
			{
				if (_avgLogData == null)
				{
					_avgLogData = new List<AvgLogData>();
				}
				AvgLogData item = default(AvgLogData);
				item.name = name;
				item.dialogue = dialogue;
				_avgLogData.Add(item);
			}
		}

		public void Reset()
		{
			if (_avgLogData != null)
			{
				_avgLogData.Clear();
			}
			if ((bool)_avgLogUI && _avgLogUI.gameObject.activeInHierarchy)
			{
				OnReturnBtnClick();
			}
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			AvgUIItem component = scrollViewItem.GetComponent<AvgUIItem>();
			int index = _avgLogData.Count - 1 - idx;
			component.SetItem(idx, _avgLogData[index].name, _avgLogData[index].dialogue);
		}

		private void OnAvgLogBtnClick()
		{
			if ((bool)_avgLogBtn)
			{
				_avgLogBtn.gameObject.SetGoActive(bActive: false);
			}
			Event.Dispatch(1, new AvgUILogEvent());
			LogDetailOpen(val: true);
		}

		private void OnReturnBtnClick()
		{
			if ((bool)_avgLogBtn)
			{
				_avgLogBtn.gameObject.SetGoActive(bActive: true);
			}
			Event.Dispatch(2, new AvgUILogEvent());
			LogDetailOpen(val: false);
		}
	}
}
