using UnityEngine;

namespace Game.Gui.Component.Identify
{
	public class UIIdentifyBase : MonoBehaviour
	{
		[SerializeField]
		protected UITweener[] showTweeners;

		[SerializeField]
		protected UITweener[] hideTweeners;

		public virtual void Show()
		{
			for (int i = 0; i < showTweeners.Length; i++)
			{
				showTweeners[i].ResetToBeginning();
				showTweeners[i].PlayForward();
			}
		}

		public virtual void Hide()
		{
			for (int i = 0; i < hideTweeners.Length; i++)
			{
				hideTweeners[i].ResetToBeginning();
				hideTweeners[i].PlayForward();
			}
		}
	}
}
