using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Conquering
{
	public class UIConqueringEditTeamTab : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btn;

		public int TeamID;

		public Action<int> OnClickAction { get; set; }

		public UIButton Btn => _btn;

		private void Awake()
		{
			_btn.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonOnClick;
		}

		private void ButtonOnClick(GameObject go)
		{
			if (OnClickAction != null)
			{
				OnClickAction(TeamID);
			}
		}
	}
}
