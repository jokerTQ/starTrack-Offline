using UnityEngine;

namespace Game.Gui.UIBasse
{
	public abstract class UISelectPanelBase : MonoBehaviour
	{
		public void ShowPanel()
		{
			base.gameObject.SetActive(value: true);
			OnShowPanel();
		}

		public void ClosePanel()
		{
			base.gameObject.SetActive(value: false);
			OnClosePanel();
		}

		protected abstract void OnShowPanel();

		protected abstract void OnClosePanel();
	}
}
