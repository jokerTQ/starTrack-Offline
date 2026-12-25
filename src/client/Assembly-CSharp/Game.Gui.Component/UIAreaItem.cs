using UnityEngine;

namespace Game.Gui.Component
{
	public class UIAreaItem : MonoBehaviour
	{
		private int _areaID;

		private UIButton _areaButton;

		[SerializeField]
		private UILabel _areaName;

		[SerializeField]
		private UIAreaMenu uiAreaMenu;

		private void Awake()
		{
			_areaButton = GetComponent<UIButton>();
			_areaButton.onClick.Add(new EventDelegate(OnAreaBtnClicked));
		}

		public void SetAreaItem(int indexID, string areaName)
		{
			_areaName.text = areaName;
			_areaID = indexID;
		}

		public void OnAreaBtnClicked()
		{
			uiAreaMenu.AreaID = _areaID;
			uiAreaMenu.dropdown.HideMenu();
			if (uiAreaMenu.areaItemEvent != null)
			{
				uiAreaMenu.areaItemEvent();
			}
		}
	}
}
