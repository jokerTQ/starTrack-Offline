using System;
using Game.Core.Extension;
using Game.Gui.Component.Common;

namespace Game.Gui.Component.Battle.ContinueMenu
{
	public class UIConfirm : UIClickBase
	{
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

		public bool BtnEnabled
		{
			get
			{
				return (bool)Btn && Btn.isEnabled;
			}
			set
			{
				if ((bool)Btn)
				{
					Btn.isEnabled = value;
				}
			}
		}

		public Action OnClickCb { get; set; }

		protected override void OnDestroy()
		{
			_btn = null;
			OnClickCb = null;
			base.OnDestroy();
		}

		protected override void OnLeftClick(bool isHeavy)
		{
			OnClickCb.SafeInvoke();
		}
	}
}
