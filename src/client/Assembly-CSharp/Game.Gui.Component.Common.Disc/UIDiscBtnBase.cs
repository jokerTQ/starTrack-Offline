using System;
using UnityEngine;

namespace Game.Gui.Component.Common.Disc
{
	public abstract class UIDiscBtnBase<T> : UIClickBase
	{
		[SerializeField]
		private T _btnType;

		private UIButton _nguiBtn;

		private UIButton NGUIBtn
		{
			get
			{
				if (!_nguiBtn)
				{
					_nguiBtn = GetComponent<UIButton>();
				}
				return _nguiBtn;
			}
		}

		public T EnButton => _btnType;

		public bool BtnEnabled
		{
			get
			{
				return NGUIBtn.isEnabled;
			}
			set
			{
				NGUIBtn.isEnabled = value;
				base.enabled = value;
			}
		}

		public Action<T, bool> OnClickCB { get; set; }

		public bool IsVisible => IsObjectVisible(base.gameObject);

		protected override void OnDestroy()
		{
			_nguiBtn = null;
			OnClickCB = null;
			base.OnDestroy();
		}

		protected override void OnLeftClick(bool isHeavy)
		{
			if (OnClickCB != null)
			{
				OnClickCB(EnButton, isHeavy);
			}
		}

		private bool IsObjectVisible(GameObject go)
		{
			Camera camera = NGUITools.FindCameraForLayer(go.layer);
			Collider collider = go.collider;
			Vector3 inPos = camera.WorldToScreenPoint(collider.bounds.center);
			if (UICamera.Raycast(inPos))
			{
				return (bool)UICamera.lastHit.collider && UICamera.lastHit.collider == collider;
			}
			return false;
		}
	}
}
