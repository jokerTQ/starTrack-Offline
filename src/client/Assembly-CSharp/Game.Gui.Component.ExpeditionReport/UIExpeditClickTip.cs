using UnityEngine;

namespace Game.Gui.Component.ExpeditionReport
{
	public class UIExpeditClickTip : UIExpeditSubUIBase
	{
		[SerializeField]
		protected UIWidget uiWidget;

		public void Init()
		{
			InitBase();
			uiWidget.alpha = 0f;
		}
	}
}
