using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Explore
{
	public class SubContentBase : MonoBehaviour
	{
		[SerializeField]
		protected UIWidget uiWidget;

		[SerializeField]
		protected UITweener[] showTweeners;

		private bool isHiding;

		public bool IsHiding => isHiding;

		public virtual void Show()
		{
			if (isHiding)
			{
				for (int i = 0; i < showTweeners.Length; i++)
				{
					showTweeners[i].ResetToBeginning();
					showTweeners[i].PlayForward();
				}
				isHiding = false;
			}
		}

		public virtual void Hide()
		{
			if (!isHiding)
			{
				uiWidget.alpha = 0f;
				isHiding = true;
			}
		}
	}
}
