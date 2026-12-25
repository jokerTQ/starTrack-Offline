using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Common.Clickable
{
	[ClickableSpecialCase(1, typeof(CheckAndCancelUIInputFocus))]
	public class CheckAndCancelUIInputFocus : IClickableSpecialCase
	{
		public bool IsSpecialCase()
		{
			Debug.Log("****************  check uiinput special case");
			if (UIInput.selection != null && UIInput.selection.isSelected)
			{
				UIInputFocusChecker.unfocusCnt = 0;
				UIInput.selection.SendMessage("OnSelect", false, SendMessageOptions.DontRequireReceiver);
				return true;
			}
			if (UIInputFocusChecker.unfocusCnt == 0)
			{
				return false;
			}
			UIInputFocusChecker.unfocusCnt = 0;
			return true;
		}
	}
}
