using UnityEngine;

namespace Game.Gui.Component.Common
{
	public abstract class UIWindowBase : MonoBehaviour, IShowHide
	{
		public void Hide(object obj = null)
		{
			base.transform.localScale = Vector3.zero;
			OnHide(obj);
		}

		public void Show(object obj = null)
		{
			base.transform.localScale = Vector3.one;
			OnShow(obj);
		}

		protected virtual void OnHide(object obj)
		{
		}

		protected virtual void OnShow(object obj)
		{
		}
	}
}
