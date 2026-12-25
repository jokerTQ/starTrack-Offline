using System;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Backpack
{
	public class ItemOperatButton : UIClickBase
	{
		[SerializeField]
		private UILabel _label;

		[SerializeField]
		private UISprite _backGround;

		private Action _clickCB;

		public UILabel Label => _label;

		public float Width
		{
			get
			{
				if (_backGround == null)
				{
					return 0f;
				}
				return _backGround.width;
			}
		}

		public float Height
		{
			get
			{
				if (_backGround == null)
				{
					return 0f;
				}
				return _backGround.height;
			}
		}

		public Action OnClickCB
		{
			get
			{
				return _clickCB;
			}
			set
			{
				base.gameObject.GetOrAddComponent<UIEventListener>().onClick = OnBtnClick;
				_clickCB = value;
			}
		}

		public void OnBtnClick(GameObject go)
		{
			if (_clickCB != null)
			{
				_clickCB();
			}
		}
	}
}
