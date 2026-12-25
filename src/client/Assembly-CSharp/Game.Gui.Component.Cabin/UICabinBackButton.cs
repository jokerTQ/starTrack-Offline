using UnityEngine;

namespace Game.Gui.Component.Cabin
{
	public class UICabinBackButton : UICabinBase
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
