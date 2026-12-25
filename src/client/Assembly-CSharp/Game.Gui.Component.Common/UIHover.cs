using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIHover : MonoBehaviour
	{
		public delegate void EventHandler(bool isHover);

		public event EventHandler MouseHover;

		private void OnHover(bool isHover)
		{
			if (this.MouseHover != null)
			{
				this.MouseHover(isHover);
			}
		}
	}
}
