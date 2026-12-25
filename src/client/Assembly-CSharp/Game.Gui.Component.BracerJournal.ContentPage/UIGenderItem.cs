using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UIGenderItem : MonoBehaviour
	{
		public UILabel genderLabel;

		[HideInInspector]
		public int genderID;

		[SerializeField]
		private UIGenderMenu _uiGenderMenu;

		[SerializeField]
		private UIButton _genderButton;

		[SerializeField]
		private UICardProfile _uiCardProfile;

		private void Awake()
		{
			_genderButton.onClick.Add(new EventDelegate(OnGenderBtnClicked));
		}

		public void OnGenderBtnClicked()
		{
			_uiGenderMenu.dropdown.HideMenu();
			_uiGenderMenu.GenderID = genderID;
			_uiCardProfile.CheckDataChanged();
		}
	}
}
