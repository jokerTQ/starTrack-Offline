using UnityEngine;

namespace Game.Gui.Component.Cabin.Components
{
	public class UIHidableLabel : MonoBehaviour
	{
		[SerializeField]
		protected UILabel label;

		[SerializeField]
		protected Transform objParent;

		protected bool isHiding;

		public UILabel Label => label;

		public virtual void Init()
		{
			isHiding = false;
			label.text = string.Empty;
		}

		public void SetText(string text)
		{
			label.text = text;
			Show();
		}

		protected void Show()
		{
			if (isHiding)
			{
				objParent.localScale = Vector3.one;
				isHiding = false;
			}
		}

		public void Hide()
		{
			if (!isHiding)
			{
				objParent.localScale = Vector3.zero;
				isHiding = true;
			}
		}
	}
}
