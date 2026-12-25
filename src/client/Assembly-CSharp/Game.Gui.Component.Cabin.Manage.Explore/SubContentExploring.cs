using Game.Gui.Component.Common.ProcessBar;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Explore
{
	public class SubContentExploring : SubContentBase
	{
		[SerializeField]
		private UIProcessBar uiProcessBar;

		public float ProcessPercent => uiProcessBar.CurPercent;

		public void SetProcessBarValue(float secondsLeft, float totalSeconds)
		{
			uiProcessBar.SetValue(secondsLeft, totalSeconds);
		}

		public void UpdateProcessBar()
		{
			uiProcessBar.UpdateValue();
		}

		public void AddProcessDoneCB(UIProcessBar.ProcessDoneCB callback)
		{
			uiProcessBar.AddProcessDoneCB(callback);
		}
	}
}
