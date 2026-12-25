using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Battle.Sbreak
{
	public class UISbreakBtnCtrl : MonoBehaviour
	{
		private bool _isEnabled;

		private bool _isOrder;

		[SerializeField]
		private UISbreakBtn _deactive;

		[SerializeField]
		private UISbreakBtn _active;

		[SerializeField]
		private UISbreakBtn _cancel;

		private float _lastTime;

		private float _cdTime = 1f;

		private bool IsCooldown => Time.time - _lastTime < _cdTime;

		public bool IsEnabled
		{
			get
			{
				return _isEnabled;
			}
			set
			{
				_isEnabled = value;
				OnSwitch();
			}
		}

		public bool IsOrder
		{
			get
			{
				return _isOrder;
			}
			set
			{
				_isOrder = value;
				OnSwitch();
			}
		}

		public Action OnClickCB { get; set; }

		public void Cancel()
		{
			OnBtnClick(_cancel);
		}

		private void Start()
		{
			if ((bool)_active)
			{
				_active.OnClickCB = OnBtnClick;
			}
			if ((bool)_cancel)
			{
				_cancel.OnClickCB = OnBtnClick;
			}
		}

		private void OnBtnClick(UISbreakBtn btn)
		{
			if (!IsCooldown)
			{
				_lastTime = Time.time;
				IsOrder = btn == _active;
				OnClickCB.SafeInvoke();
			}
		}

		private void OnSwitch()
		{
			_deactive.gameObject.SetGoActive(!IsEnabled);
			_active.gameObject.SetGoActive(IsEnabled && !IsOrder);
			_cancel.gameObject.SetGoActive(IsEnabled && IsOrder);
		}
	}
}
