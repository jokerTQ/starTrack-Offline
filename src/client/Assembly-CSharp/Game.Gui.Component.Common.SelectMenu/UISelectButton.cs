using System;
using UnityEngine;

namespace Game.Gui.Component.Common.SelectMenu
{
	public abstract class UISelectButton : UIClickBase
	{
		[SerializeField]
		protected UISprite _icon;

		[SerializeField]
		protected UILabel _name;

		[SerializeField]
		protected UILabel _num;

		private bool _isActive = true;

		private Color _normalColor = Color.white;

		private Color _starPlateBuffColor = Color.green;

		private Color _disabledColor = Color.grey;

		protected bool _isStarPlateBuff;

		protected Color Color => (!_isActive) ? _disabledColor : _normalColor;

		protected Color nameColor
		{
			get
			{
				if (_isActive)
				{
					if (_isStarPlateBuff)
					{
						return _starPlateBuffColor;
					}
					return _normalColor;
				}
				return _disabledColor;
			}
		}

		public bool IsActive
		{
			get
			{
				return _isActive;
			}
			set
			{
				_isActive = value;
				_icon.color = Color;
				_name.color = nameColor;
				_num.color = Color;
				OnActivate(_isActive);
			}
		}

		public int Index { get; set; }

		public Action<UISelectButton> OnClickCB { get; set; }

		public Action<UISelectButton, bool> OnHoverCB { get; set; }

		protected override void OnLeftClick(bool isHeavy)
		{
			if (OnClickCB != null)
			{
				OnClickCB(this);
			}
		}

		protected virtual void OnActivate(bool bAct)
		{
		}

		private void OnHover(bool isOver)
		{
			if (OnHoverCB != null)
			{
				OnHoverCB(this, isOver);
			}
		}

		protected override void OnDestroy()
		{
			OnClickCB = null;
			OnHoverCB = null;
			base.OnDestroy();
		}
	}
}
