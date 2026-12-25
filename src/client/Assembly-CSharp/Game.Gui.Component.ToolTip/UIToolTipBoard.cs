using UnityEngine;

namespace Game.Gui.Component.ToolTip
{
	public class UIToolTipBoard : MonoBehaviour
	{
		[SerializeField]
		public ToolTipAnchor anchor;

		[SerializeField]
		public UITable uiTable;

		[SerializeField]
		public UILabel lbTitle;

		[SerializeField]
		public UILabel lbContent;

		[SerializeField]
		public UISprite spBG;
	}
}
