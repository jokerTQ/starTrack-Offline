using System.Collections.Generic;
using Game.Battle.TimeLine;
using UnityEngine;

namespace Game.Gui.Component.Battle.Timeline
{
	public class UITimeLine : MonoBehaviour
	{
		private UIWidget _widget;

		[SerializeField]
		private GameObject _tlCardPrf;

		private List<TLHotPoint> _hotPoints;

		private UIDelayCtrl _delayCtrl;

		private List<UITimeLineCard> _mainQueue;

		private List<UITimeLineCard> _preViews;

		private TimeLinePreData _preData;

		private UIWidget Widget
		{
			get
			{
				if (!_widget)
				{
					_widget = GetComponent<UIWidget>();
				}
				return _widget;
			}
		}

		public void CreateUICard(TimeLineData data)
		{
			if (_mainQueue == null)
			{
				Init();
			}
			UITimeLineCard uITimeLineCard = CreateCard(data);
			uITimeLineCard.SmoothMoveTo(GetHP(data.ID));
		}

		public void Resurrect(TimeLineData data)
		{
			if (data != null)
			{
				CreateCard(data);
				RefreshMainQueue();
			}
		}

		public void RemoveUICard(TimeLineData data)
		{
			UITimeLineCard uITimeLineCard = FindListCard(_mainQueue, data);
			if (!(uITimeLineCard == null))
			{
				Object.Destroy(uITimeLineCard.gameObject);
				_mainQueue.Remove(uITimeLineCard);
				RefreshMainQueueSmooth();
			}
		}

		public void PreView(TimeLinePreData preData)
		{
			UnPreView();
			for (int i = 0; i < preData.New.Count; i++)
			{
				AddPreViewCard(preData.New[i]);
			}
			RefreshMainQueue();
			_preData = preData;
		}

		public void PreviewCancel()
		{
			UnPreView();
			RefreshMainQueue();
		}

		public void AcceptPreView()
		{
			if (_preData != null)
			{
				for (int i = 0; i < _preData.Old.Count; i++)
				{
					UITimeLineCard uITimeLineCard = FindListCard(_mainQueue, _preData.Old[i]);
					Object.Destroy(uITimeLineCard.gameObject);
					_mainQueue.Remove(uITimeLineCard);
				}
				_preViews.Clear();
				RefreshMainQueueSmooth();
				_preData = null;
				_delayCtrl.Hide();
			}
		}

		public void SBreak()
		{
			RefreshMainQueue();
		}

		public void ChangeUpdate(List<TimeLineData> datas)
		{
			Clear();
			for (int i = 0; i < datas.Count; i++)
			{
				CreateCard(datas[i]);
			}
			RefreshMainQueue();
		}

		public void Hide()
		{
			Widget.alpha = 0f;
		}

		public void Show()
		{
			Widget.alpha = 1f;
		}

		public void Clear()
		{
			for (int i = 0; i < _mainQueue.Count; i++)
			{
				Object.Destroy(_mainQueue[i].gameObject);
			}
			_mainQueue.Clear();
			_preViews.Clear();
		}

		public void RefreshMainQueue()
		{
			for (int i = 0; i < _mainQueue.Count; i++)
			{
				_mainQueue[i].SetPosTo(GetHP(_mainQueue[i].ID));
			}
		}

		private void Start()
		{
			_widget = GetComponent<UIWidget>();
			if (_mainQueue == null)
			{
				Init();
			}
		}

		private UITimeLineCard FindListCard(List<UITimeLineCard> list, TimeLineData data)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].Same(data))
				{
					return list[i];
				}
			}
			return null;
		}

		private TLHotPoint GetHP(int index)
		{
			if (index >= _hotPoints.Count)
			{
				return _hotPoints[_hotPoints.Count - 1];
			}
			return _hotPoints[index];
		}

		private UITimeLineCard CreateCard(TimeLineData data)
		{
			GameObject gameObject = (GameObject)Object.Instantiate(_tlCardPrf);
			gameObject.transform.parent = base.transform;
			gameObject.transform.localScale = Vector3.one;
			gameObject.name = data.Name;
			UITimeLineCard component = gameObject.GetComponent<UITimeLineCard>();
			component.SetData(data);
			component.SetPosTo(GetHP(data.ID + 1));
			_mainQueue.Add(component);
			return component;
		}

		private void AddPreViewCard(TimeLineData data)
		{
			UITimeLineCard uITimeLineCard = CreateCard(data);
			_preViews.Add(uITimeLineCard);
			_delayCtrl.Show(uITimeLineCard);
		}

		private void Init()
		{
			_mainQueue = new List<UITimeLineCard>();
			_preViews = new List<UITimeLineCard>();
			_delayCtrl = GetComponent<UIDelayCtrl>();
			InitHotPoints();
		}

		private void InitHotPoints()
		{
			_hotPoints = new List<TLHotPoint>();
			TLHotPoint[] componentsInChildren = GetComponentsInChildren<TLHotPoint>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				_hotPoints.Add(componentsInChildren[i]);
			}
		}

		private void RefreshMainQueueSmooth()
		{
			for (int i = 0; i < _mainQueue.Count; i++)
			{
				_mainQueue[i].SmoothMoveTo(GetHP(_mainQueue[i].ID));
			}
		}

		private void UnPreView()
		{
			for (int i = 0; i < _preViews.Count; i++)
			{
				Object.Destroy(_preViews[i].gameObject);
				_mainQueue.Remove(_preViews[i]);
			}
			_preViews.Clear();
			_preData = null;
			_delayCtrl.Hide();
		}
	}
}
