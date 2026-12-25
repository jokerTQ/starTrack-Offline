using System;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Login
{
	public class UIClickPart : MonoBehaviour
	{
		public delegate void OnClick(int LabelNumber);

		public OnClick DoClick { get; set; }

		private void Awake()
		{
			GetComponent<UIClickDelegate>().DoLeftClick = DoLeftClick;
		}

		private void DoLeftClick()
		{
			DoClick(Convert.ToInt32(base.name));
		}
	}
}
