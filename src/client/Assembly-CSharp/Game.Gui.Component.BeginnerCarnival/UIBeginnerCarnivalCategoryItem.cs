using System;
using Game.Common;
using Game.Player.BeginnerCarnival;
using UnityEngine;

namespace Game.Gui.Component.BeginnerCarnival
{
	public class UIBeginnerCarnivalCategoryItem : MonoBehaviour
	{
		[SerializeField]
		private int _categoryID;

		[SerializeField]
		private UIButton _btn;

		[SerializeField]
		private GameObject _goNotifier;

		[SerializeField]
		private GameObject _goSelected;

		private int _day;

		private int _selectingCategoryID;

		private Action<int> _onClickAction;

		private void Awake()
		{
			CommonUtil.SetNGUIListinerClick(_btn, ButtonOnClick);
		}

		public void SetInfoAndUpdate(int day, int selectintCategoryID)
		{
			_day = day;
			_selectingCategoryID = selectintCategoryID;
			UpdateInfo();
		}

		public void SetOnClickAction(Action<int> action)
		{
			_onClickAction = action;
		}

		private void ButtonOnClick(GameObject go)
		{
			if (_onClickAction != null)
			{
				_onClickAction(_categoryID);
			}
		}

		private void UpdateInfo()
		{
			bool bActive = BeginnerCarnivalUtil.HasAnyUnrewardInCategory(_day, _categoryID);
			_goNotifier.SetGoActive(bActive);
			_goSelected.SetGoActive(_categoryID == _selectingCategoryID);
		}
	}
}
