using UnityEngine;

namespace Game.Gui.Component.Production
{
	public class UIProductionBase : MonoBehaviour
	{
		[SerializeField]
		private UITweener showTweener;

		[SerializeField]
		private UITweener hideTweener;

		private bool isHiding;

		public bool IsHiding => isHiding;

		public bool IsTweenMoving
		{
			get
			{
				if (showTweener != null && showTweener.enabled)
				{
					return true;
				}
				if (hideTweener != null && hideTweener.enabled)
				{
					return true;
				}
				return false;
			}
		}

		protected virtual void Awake()
		{
			showTweener.ResetToBeginning();
			isHiding = true;
		}

		public virtual void Show()
		{
			if (isHiding)
			{
				showTweener.ResetToBeginning();
				showTweener.PlayForward();
				isHiding = false;
			}
		}

		public virtual void Hide()
		{
			if (!isHiding)
			{
				hideTweener.ResetToBeginning();
				hideTweener.PlayForward();
				isHiding = true;
			}
		}
	}
}
