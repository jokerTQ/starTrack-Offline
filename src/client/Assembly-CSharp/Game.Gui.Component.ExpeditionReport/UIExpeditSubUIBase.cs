using UnityEngine;

namespace Game.Gui.Component.ExpeditionReport
{
	public class UIExpeditSubUIBase : MonoBehaviour
	{
		[SerializeField]
		protected UITweener[] showTweeners;

		private GameObject myGameObj;

		private bool isHiding = true;

		public bool IsHiding => isHiding;

		protected void InitBase()
		{
			myGameObj = base.gameObject;
			myGameObj.SetGoActive(bActive: false);
		}

		public virtual void Show()
		{
			if (isHiding)
			{
				myGameObj.SetGoActive(bActive: true);
				for (int i = 0; i < showTweeners.Length; i++)
				{
					showTweeners[i].PlayForward();
				}
				isHiding = false;
			}
		}

		public virtual void Hide()
		{
			if (!isHiding)
			{
				for (int i = 0; i < showTweeners.Length; i++)
				{
					showTweeners[i].ResetToBeginning();
				}
				myGameObj.SetGoActive(bActive: false);
				isHiding = true;
			}
		}
	}
}
