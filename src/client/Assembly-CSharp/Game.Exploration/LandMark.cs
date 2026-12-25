using System;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Exploration
{
	public class LandMark : MonoBehaviour
	{
		public UILabel Label;

		public UISprite Sprite;

		public UIButton Button;

		public UIFollow uiFollow;

		private int _cityID;

		public Action<int> OnClick;

		public Action<int, bool> OnHover;

		public int cityID
		{
			get
			{
				return _cityID;
			}
			set
			{
				_cityID = value;
			}
		}

		private void Awake()
		{
			UIEventListener.Get(Button.gameObject).onClick = OnBtnClick;
			UIEventListener.Get(Button.gameObject).onHover = OnBtnHover;
		}

		private void OnBtnClick(GameObject go)
		{
			if (OnClick != null)
			{
				OnClick(_cityID);
			}
		}

		private void OnBtnHover(GameObject go, bool state)
		{
			if (OnHover != null)
			{
				OnHover(_cityID, state);
			}
		}
	}
}
