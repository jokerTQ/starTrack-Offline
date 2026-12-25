#define LOG_DEBUG
using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Status;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common.UIStatus
{
	public class UIStatusIconCtrl : MonoBehaviour
	{
		[SerializeField]
		private UIStatusIcon _iconPrefab;

		[SerializeField]
		private UIStatusBar _barPrefab;

		private GameObjectPool _iconPool;

		private Dictionary<int, UIStatusBar> BarPool = new Dictionary<int, UIStatusBar>();

		private List<UIStatusBar> BarSortList = new List<UIStatusBar>();

		[SerializeField]
		private int _barDepthRange = 5;

		private Camera _camera;

		private UIWidget _widget;

		private float _nextUpdate;

		private GameObjectPool IconPool
		{
			get
			{
				if (_iconPool == null)
				{
					_iconPool = new GameObjectPool(base.transform, _iconPrefab);
				}
				return _iconPool;
			}
		}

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

		public int StartDepth => Widget.depth;

		public int BarDepthRange => _barDepthRange;

		public Camera MainCamera
		{
			get
			{
				if (_camera == null)
				{
					_camera = base.transform.GetComponentInParent<Camera>();
				}
				return _camera;
			}
			set
			{
				_camera = value;
				using (Dictionary<int, UIStatusBar>.Enumerator enumerator = BarPool.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.Value.Init(enumerator.Current.Value.Target, this);
					}
				}
			}
		}

		public bool HasBar(GameObject target)
		{
			int instanceID = target.GetInstanceID();
			return BarPool.ContainsKey(instanceID);
		}

		public void Clear()
		{
			BarSortList.Clear();
			foreach (UIStatusBar value in BarPool.Values)
			{
				Object.Destroy(value.gameObject);
			}
			BarPool.Clear();
		}

		public void CreateBar(GameObject target)
		{
			int instanceID = target.GetInstanceID();
			if ((bool)_barPrefab && !BarPool.ContainsKey(instanceID))
			{
				GameObject gameObject = (GameObject)Object.Instantiate(_barPrefab.gameObject);
				gameObject.transform.SetParent(base.transform, worldPositionStays: false);
				UIStatusBar component = gameObject.GetComponent<UIStatusBar>();
				component.Init(target.transform, this);
				component.DepthID = BarSortList.Count;
				BarPool.Add(instanceID, component);
				BarSortList.Add(component);
			}
		}

		public void RemoveBar(GameObject target)
		{
			int instanceID = target.GetInstanceID();
			if (BarPool.ContainsKey(instanceID))
			{
				BarSortList.Remove(BarPool[instanceID]);
				BarPool[instanceID].Destroy();
				BarPool.Remove(instanceID);
			}
		}

		public void ShowBar(GameObject target)
		{
			int instanceID = target.GetInstanceID();
			if (BarPool.ContainsKey(instanceID))
			{
				BarPool[instanceID].Show();
			}
		}

		public void HideBar(GameObject target)
		{
			int instanceID = target.GetInstanceID();
			if (BarPool.ContainsKey(instanceID))
			{
				BarPool[instanceID].Hide();
			}
		}

		public void AddStatus(GameObject target, Status status)
		{
			int instanceID = target.GetInstanceID();
			if (status.HasIcon() && BarPool.ContainsKey(instanceID))
			{
				UIStatusIcon uIStatusIcon = IconPool.Get<UIStatusIcon>(base.transform);
				uIStatusIcon.transform.localPosition = Vector3.zero;
				uIStatusIcon.SetStatus(status);
				BarPool[instanceID].AddStatus(uIStatusIcon);
			}
		}

		public void RemoveStatus(GameObject target, Status status)
		{
			int instanceID = target.GetInstanceID();
			if (status.HasIcon() && BarPool.ContainsKey(instanceID))
			{
				BarPool[instanceID].RemoveStatus(status);
			}
		}

		public void ClearStatus(GameObject target)
		{
			int instanceID = target.GetInstanceID();
			if (BarPool.ContainsKey(instanceID))
			{
				BarPool[instanceID].ClearStatus();
			}
		}

		public void Show()
		{
			Widget.alpha = 1f;
		}

		public void Hide()
		{
			Widget.alpha = 0f;
		}

		private void Awake()
		{
			if (IconPool == null)
			{
			}
		}

		private void Update()
		{
			if (Time.time >= _nextUpdate)
			{
				_nextUpdate = Time.time + 0.1f;
				UpdateDepth();
			}
		}

		private void UpdateDepth()
		{
			BarSortList.Sort(SortByDistance);
			for (int i = 0; i < BarSortList.Count; i++)
			{
				BarSortList[i].DepthID = i;
			}
		}

		private static int SortByDistance(UIStatusBar a, UIStatusBar b)
		{
			if (a.Distance > b.Distance)
			{
				return -1;
			}
			if (a.Distance < b.Distance)
			{
				return 1;
			}
			if (a.DepthID > b.DepthID)
			{
				return 1;
			}
			if (a.DepthID < b.DepthID)
			{
				return -1;
			}
			return 0;
		}

		private void LogSort(string info)
		{
			Log.Debug($"------------{info}------------");
			for (int i = 0; i < BarSortList.Count; i++)
			{
				Log.Debug(string.Format("({2}){0} : {1}", BarSortList[i].Target.name, BarSortList[i].Distance, BarSortList[i].DepthID));
			}
		}
	}
}
