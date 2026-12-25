#define LOG_DEBUG
using System.Collections.Generic;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel;
using TitanUtil;
using UnityEngine;

namespace Game.Exploration.Ui
{
	public class UIDistrictQuestList : PanelBase
	{
		[SerializeField]
		private UIButton _btnAccept;

		[SerializeField]
		private UIButton _btnForward;

		[SerializeField]
		private UIButton _btnBackward;

		[SerializeField]
		private List<GameObject> _questBtns;

		[SerializeField]
		private UIPlayTween _playTween;

		[SerializeField]
		private List<UILabel> _labels;

		[SerializeField]
		private UILabel _pageNum;

		[SerializeField]
		private List<UILabel> _locLabels;

		private int _nowPage = 1;

		private int _pageCount;

		private List<int> _eventList;

		private int _target = -1;

		public Dictionary<int, int> QuestList;

		public UIPlayTween PlayTween => _playTween;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
			UIEventListener.Get(_btnAccept.gameObject).onClick = Accept;
			UIEventListener.Get(_btnForward.gameObject).onClick = Forward;
			UIEventListener.Get(_btnBackward.gameObject).onClick = Backward;
			for (int i = 0; i < _questBtns.Count; i++)
			{
				UIEventListener.Get(_questBtns[i].gameObject).onClick = QuestGrid;
			}
		}

		private void Update()
		{
			if (_target != -1)
			{
				_btnAccept.isEnabled = true;
			}
			else
			{
				_btnAccept.isEnabled = false;
			}
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		public void OpenQuestList()
		{
			if (QuestList.Count % _labels.Count > 0 && QuestList.Count > 1)
			{
				_pageCount = QuestList.Count / _labels.Count + 1;
			}
			else if (QuestList.Count < _labels.Count)
			{
				_pageCount = 1;
			}
			else
			{
				_pageCount = QuestList.Count / _labels.Count;
			}
			UpdatePageNum();
			if (QuestList.Count == 0)
			{
				ResetBtns();
			}
			else
			{
				ResetContent();
			}
			_playTween.tweenGroup = 11;
			_playTween.Play(forward: true);
		}

		public void CloseQuestList()
		{
			_playTween.tweenGroup = 19;
			_playTween.Play(forward: true);
		}

		private void UpdatePageNum()
		{
			_pageNum.text = _nowPage + "/" + _pageCount;
		}

		private void ResetContent()
		{
			int num = 0;
			int num2 = 0;
			int num3 = QuestList.Count % _labels.Count;
			int[] array = new int[QuestList.Count];
			_eventList = new List<int>();
			QuestList.Keys.CopyTo(array, 0);
			if (_nowPage < _pageCount)
			{
				num = (_nowPage - 1) * _labels.Count;
				num2 = num + _labels.Count;
			}
			else if (num3 > 0)
			{
				num = (_nowPage - 1) * _labels.Count;
				num2 = num + num3;
			}
			else
			{
				num = (_nowPage - 1) * _labels.Count;
				num2 = num + _labels.Count;
			}
			ResetBtns();
			int num4 = 0;
			int num5 = num;
			while (num5 < num2)
			{
				R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(QuestList[array[num5]]);
				R_DesignDistrictEventRow row2 = RTDesignUtil.DistrictEventForm.GetRow(array[num5]);
				_questBtns[num4].gameObject.SetGoActive(bActive: true);
				_labels[num4].text = row.Name;
				_locLabels[num4].text = row2.NpcNameString;
				_eventList.Add(array[num5]);
				num5++;
				num4++;
			}
		}

		private void Accept(GameObject go)
		{
			if (_target != -1)
			{
				PanelDistrictMap panel = BR.GCorePanelMgr.GetPanel<PanelDistrictMap>();
				int iRowId = _eventList[_target];
				R_DesignDistrictEventRow row = RTDesignUtil.DistrictEventForm.GetRow(iRowId);
				panel.Event.Dispatch(5, new PanelDistrictMapEvent(row.DistrictID, row.NpcID));
				CloseQuestList();
			}
			_target = -1;
		}

		private void Forward(GameObject go)
		{
			if (_nowPage < _pageCount)
			{
				_nowPage++;
				ResetContent();
				UpdatePageNum();
			}
		}

		private void Backward(GameObject go)
		{
			if (_nowPage > 1)
			{
				_nowPage--;
				ResetContent();
				UpdatePageNum();
			}
		}

		private void QuestGrid(GameObject go)
		{
			_target = _questBtns.IndexOf(go);
			Log.Debug("on click index = {0}", _target);
		}

		private void ResetBtns()
		{
			for (int i = 0; i < _questBtns.Count; i++)
			{
				_questBtns[i].gameObject.SetGoActive(bActive: false);
				_questBtns[i].GetComponent<UIToggle>().Set(state: false);
			}
		}
	}
}
