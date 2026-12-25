using System;
using UnityEngine;

namespace Game.Gui.Component.Common.Bar
{
	public class UIBarCtrl : MonoBehaviour
	{
		public bool IsAddSupValue;

		private UIBar _bar;

		private UIFollow _follower;

		private UIWidget _widget;

		public Action OnFinish
		{
			get
			{
				return Bar.OnFinish;
			}
			set
			{
				Bar.OnFinish = value;
			}
		}

		private UIBar Bar
		{
			get
			{
				if (!_bar)
				{
					_bar = GetComponent<UIBar>();
				}
				return _bar;
			}
		}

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

		public void SetValue(float val, float max)
		{
			Bar.Value = val;
			Bar.Max = max;
		}

		public void UpdateToValue(float val, float max)
		{
			Bar.Max = max;
			Bar.UpdateToValue(val);
		}

		public void UpdateToValue(float val, float max, Action callback)
		{
			Bar.Max = max;
			Bar.UpdateToValue(val);
			Bar.OnFinish = callback;
		}

		public void SetFollow(Transform target, Camera camera)
		{
			if ((bool)Follower)
			{
				Follower.SetTarget(target, camera);
			}
		}

		public void Show()
		{
			Widget.alpha = 1f;
			if ((bool)Follower)
			{
				Follower.enabled = true;
			}
		}

		public void Hide()
		{
			Widget.alpha = 0f;
			if ((bool)Follower)
			{
				Follower.enabled = false;
			}
		}

		public void Skip()
		{
			Bar.Skip();
		}

		private void Awake()
		{
			_bar = GetComponent<UIBar>();
			_follower = GetComponent<UIFollow>();
			_widget = GetComponent<UIWidget>();
		}
	}
}
