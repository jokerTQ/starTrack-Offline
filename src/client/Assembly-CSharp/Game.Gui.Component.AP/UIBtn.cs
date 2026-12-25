using System;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.AP
{
	public class UIBtn : UIClickBase
	{
		[SerializeField]
		private UIButton _btn;

		private UIButton Btn
		{
			get
			{
				if (!_btn)
				{
					_btn = GetComponent<UIButton>();
				}
				return _btn;
			}
		}

		public bool Active
		{
			get
			{
				return Btn.isEnabled;
			}
			set
			{
				Btn.isEnabled = value;
			}
		}

		public Action OnClickCB { get; set; }

		public Action<bool> OnPressCB { get; set; }

		protected override void OnPress(bool isPressDown)
		{
			if (Active)
			{
				OnPressCB.SafeInvoke(isPressDown);
			}
		}

		protected override void OnLeftClick(bool isHeavy)
		{
			if (Active)
			{
				OnClickCB.SafeInvoke();
			}
		}

		protected override void OnDestroy()
		{
			OnClickCB = null;
			base.OnDestroy();
		}
	}
}
