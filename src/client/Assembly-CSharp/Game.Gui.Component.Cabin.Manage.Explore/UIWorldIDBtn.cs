using System;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Explore
{
	public class UIWorldIDBtn : MonoBehaviour
	{
		private Action<UIWorldIDBtn> onClickBtnCB;

		[SerializeField]
		private int worldID;

		[SerializeField]
		private UILabel uiLabel;

		[SerializeField]
		private UIButton uiButton;

		public int WorldID => worldID;

		public string WorldName
		{
			get
			{
				if (uiLabel == null)
				{
					Log.Warn("uiLabel == null in UIWorldIDBtn.");
					return string.Empty;
				}
				return uiLabel.text;
			}
		}

		public void Init()
		{
			EventDelegate.Add(uiButton.onClick, CbOnClickBtn);
		}

		public void AddOnClickWorldBtnCB(Action<UIWorldIDBtn> callback)
		{
			onClickBtnCB = (Action<UIWorldIDBtn>)Delegate.Combine(onClickBtnCB, callback);
		}

		private void CbOnClickBtn()
		{
			if (onClickBtnCB != null)
			{
				onClickBtnCB(this);
			}
		}
	}
}
