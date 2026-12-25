using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIPageItemBase : MonoBehaviour
	{
		[SerializeField]
		protected Transform objParent;

		private GameObject myGameObj;

		protected bool isHiding;

		public GameObject MyGameObj
		{
			get
			{
				if (myGameObj == null)
				{
					myGameObj = objParent.gameObject;
				}
				return myGameObj;
			}
		}

		public virtual void Show()
		{
			if (isHiding)
			{
				objParent.localScale = Vector3.one;
				isHiding = false;
			}
		}

		public virtual void Hide()
		{
			if (!isHiding)
			{
				objParent.localScale = Vector3.zero;
				isHiding = true;
			}
		}
	}
}
