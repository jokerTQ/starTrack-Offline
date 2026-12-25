using UnityEngine;

namespace Game.Gui.UIBasse
{
	public abstract class UIAutoCreateItemBase : MonoBehaviour
	{
		protected UIAutoCreateListBase uIStableListBase;

		protected int slotIndex;

		public void InitAndShow(UIAutoCreateListBase parent, int idx, bool isUpdate)
		{
			base.gameObject.SetActive(value: true);
			uIStableListBase = parent;
			slotIndex = idx;
			ShowData(isUpdate);
		}

		protected abstract void ShowData(bool isUpdate);
	}
}
