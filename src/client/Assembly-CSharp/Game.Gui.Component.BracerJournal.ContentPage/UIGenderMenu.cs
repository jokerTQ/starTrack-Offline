using Game.Design;
using Game.Gui.Component.Common.Dropdown;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UIGenderMenu : MonoBehaviour
	{
		public UIDropdown dropdown;

		private int _genderID;

		private UIGenderItem[] _genderArray;

		[SerializeField]
		private UILabel _genderLabel;

		public int GenderID
		{
			get
			{
				return _genderID;
			}
			set
			{
				_genderID = value;
				_genderLabel.text = RTDesignUtil.TextForm.GetText(987 + _genderID);
				dropdown.HideMenu();
			}
		}

		private void Awake()
		{
			_genderArray = GetComponentsInChildren<UIGenderItem>(includeInactive: true);
			for (int i = 0; i < _genderArray.Length; i++)
			{
				_genderArray[i].genderID = i;
				_genderArray[i].genderLabel.text = RTDesignUtil.TextForm.GetText(987 + i);
			}
		}
	}
}
