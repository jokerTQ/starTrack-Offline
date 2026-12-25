using System.Collections.Generic;
using Game.Player.Status;
using UnityEngine;

namespace Game.Gui.Component.Common.UIStatus
{
	public class UIStatusBar : MonoBehaviour
	{
		private Dictionary<int, UIStatusIcon> IconPool = new Dictionary<int, UIStatusIcon>();

		private UIFollow _follower;

		private UIWidget _widget;

		private UITable _uiTable;

		private UIStatusIconCtrl Ctrl;

		private int _depthID;

		private UIFollow Follower
		{
			get
			{
				if (!_follower)
				{
					_follower = GetComponent<UIFollow>();
				}
				return _follower;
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

		private UITable UITable
		{
			get
			{
				if (!_uiTable)
				{
					_uiTable = GetComponent<UITable>();
				}
				return _uiTable;
			}
		}

		public int DepthID
		{
			get
			{
				return _depthID;
			}
			set
			{
				_depthID = value;
				_widget.depth = Ctrl.StartDepth + _depthID * Ctrl.BarDepthRange;
				foreach (KeyValuePair<int, UIStatusIcon> item in IconPool)
				{
					item.Value.Depth = _widget.depth + 1;
				}
			}
		}

		public Transform Target => Follower.Target;

		public float Distance
		{
			get
			{
				if (!Target || !Ctrl.MainCamera)
				{
					return 0f;
				}
				return Vector3.Distance(Target.position, Ctrl.MainCamera.transform.position);
			}
		}

		public void Init(Transform target, UIStatusIconCtrl ctrl)
		{
			Ctrl = ctrl;
			if ((bool)Follower)
			{
				Follower.SetTarget(target, ctrl.MainCamera);
			}
		}

		public void AddStatus(UIStatusIcon icon)
		{
			if (IconPool.ContainsKey(icon.Status.Id))
			{
				icon.Recycle();
				return;
			}
			IconPool.Add(icon.Status.Id, icon);
			icon.transform.parent = base.transform;
			SortIcon();
		}

		public void RemoveStatus(Status status)
		{
			if (IconPool.ContainsKey(status.Id))
			{
				IconPool[status.Id].Recycle();
				IconPool.Remove(status.Id);
				SortIcon();
			}
		}

		public void ClearStatus()
		{
			foreach (KeyValuePair<int, UIStatusIcon> item in IconPool)
			{
				item.Value.Recycle();
			}
			IconPool.Clear();
		}

		public void Destroy()
		{
			ClearStatus();
			Object.Destroy(base.gameObject);
		}

		public void Show()
		{
			Widget.alpha = 1f;
			base.gameObject.SetGoActive(bActive: true);
		}

		public void Hide()
		{
			Widget.alpha = 0f;
			base.gameObject.SetGoActive(bActive: false);
		}

		private void Awake()
		{
			_follower = GetComponent<UIFollow>();
			_widget = GetComponent<UIWidget>();
			_uiTable = GetComponent<UITable>();
		}

		private void SortIcon()
		{
			List<UIStatusIcon> list = new List<UIStatusIcon>();
			foreach (KeyValuePair<int, UIStatusIcon> item in IconPool)
			{
				list.Add(item.Value);
			}
			list.Sort(SortByIconId);
			for (int i = 0; i < list.Count; i++)
			{
				list[i].name = i.ToString();
			}
			UITable.repositionNow = true;
		}

		private static int SortByIconId(UIStatusIcon a, UIStatusIcon b)
		{
			if (a.IconId > b.IconId)
			{
				return 1;
			}
			if (a.IconId < b.IconId)
			{
				return -1;
			}
			return 0;
		}
	}
}
