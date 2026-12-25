using UnityEngine;

namespace Game.Gui.Component.Production
{
	public class UIProductionBackButton : UIProductionBase
	{
		[SerializeField]
		private UIButton uiButton;

		public void AddOnClickCallback(EventDelegate.Callback callback)
		{
			EventDelegate.Add(uiButton.onClick, callback);
		}

		public void RemoveOnClickCallback(EventDelegate.Callback callback)
		{
			EventDelegate.Remove(uiButton.onClick, callback);
		}
	}
}
