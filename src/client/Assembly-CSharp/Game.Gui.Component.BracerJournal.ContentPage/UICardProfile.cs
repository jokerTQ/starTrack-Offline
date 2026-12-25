using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.BraceInput;
using Game.Gui.Component.PlayerIcon;
using Game.Player.General;
using Game.Player.Trigger;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UICardProfile : MonoBehaviour
	{
		private const int NAME_TEACHING_TRIGGER_ID = 95099;

		[SerializeField]
		private BRInput _nameInput;

		[SerializeField]
		private BRInput _ageInput;

		[SerializeField]
		private UIGenderMenu _uiGenderMenu;

		[SerializeField]
		private UIAreaMenu _uiAreaMenu;

		[SerializeField]
		private BRInput _nickNameInput;

		[SerializeField]
		private BRInput _introInput;

		[SerializeField]
		private UISprite _playerIcon;

		[SerializeField]
		private UIButton _dataSaveBtn;

		[SerializeField]
		private GameObject _ErrName;

		[SerializeField]
		private GameObject _ErrNickName;

		[SerializeField]
		private UIPlayerIconList _uiPlayerIconList;

		private int _chooseIcon;

		private int _age = 1;

		private void Awake()
		{
			_age = SingletonBase<PlayerGeneral>.Instance.Age;
			EventDelegate.Add(_nameInput.onChange, CheckDataChanged);
			EventDelegate.Add(_ageInput.onChange, CheckDataChanged);
			EventDelegate.Add(_nickNameInput.onChange, CheckDataChanged);
			EventDelegate.Add(_introInput.onChange, CheckDataChanged);
			EventDelegate.Add(_dataSaveBtn.onClick, OnDataSaveClicked);
			_uiAreaMenu.areaItemEvent = CheckDataChanged;
			UIEventListener.Get(_playerIcon.gameObject).onClick = OpenPlayerIconList;
		}

		private void OnEnable()
		{
			_chooseIcon = SingletonBase<PlayerGeneral>.Instance.Icon;
			SingletonBase<PlayerGeneral>.Instance.ShowIconSprite(_chooseIcon, _playerIcon);
			ProfileSync();
			SingletonBase<PlayerGeneral>.Instance.Event.AddNotExistListener(1, CbHandleSyncCmd_Reply);
			_uiPlayerIconList.Close(null);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerGeneral>.Instance.Event.RemoveExistListener(1, CbHandleSyncCmd_Reply);
			}
			_uiGenderMenu.dropdown.HideMenu();
			_uiAreaMenu.dropdown.HideMenu();
		}

		private void OpenPlayerIconList(GameObject go)
		{
			_uiPlayerIconList.OpenPanel(base.gameObject);
		}

		private void ProfileSync()
		{
			SingletonBase<PlayerGeneral>.Instance.ShowIconSprite(SingletonBase<PlayerGeneral>.Instance.Icon, _playerIcon);
			if (SingletonBase<PlayerGeneral>.Instance.ChangeNameCnt == 0)
			{
				if (_nameInput.value != string.Empty)
				{
					_nameInput.value = _nameInput.label.text;
				}
				_nameInput.collider.enabled = true;
				_introInput.collider.enabled = false;
			}
			else
			{
				_nameInput.label.text = SingletonBase<PlayerGeneral>.Instance.Name;
				_nameInput.value = SingletonBase<PlayerGeneral>.Instance.Name;
				_nameInput.collider.enabled = false;
				_introInput.collider.enabled = true;
			}
			_ErrName.SetGoActive(bActive: false);
			_age = SingletonBase<PlayerGeneral>.Instance.Age;
			_ageInput.label.text = SingletonBase<PlayerGeneral>.Instance.Age.ToString();
			_ageInput.value = SingletonBase<PlayerGeneral>.Instance.Age.ToString();
			_uiGenderMenu.GenderID = SingletonBase<PlayerGeneral>.Instance.Sex;
			_uiAreaMenu.AreaID = SingletonBase<PlayerGeneral>.Instance.Area;
			_nickNameInput.label.text = SingletonBase<PlayerGeneral>.Instance.TeamName;
			_nickNameInput.value = SingletonBase<PlayerGeneral>.Instance.TeamName;
			_ErrNickName.SetGoActive(bActive: false);
			_introInput.label.text = SingletonBase<PlayerGeneral>.Instance.Context;
			_introInput.value = SingletonBase<PlayerGeneral>.Instance.Context;
			CheckDataChanged();
		}

		private bool CheckSymbol(string message)
		{
			bool result = false;
			string pattern = "\\s*\\p{Sc}?[+-]?\\.*";
			Regex regex = new Regex(pattern);
			string text = regex.Replace(message, string.Empty);
			if (message.Length > text.Length)
			{
				BR.GSceneMgr.ShowConfirmMsg(7016, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				result = true;
			}
			return result;
		}

		private bool CheckNamePass()
		{
			if (_nameInput.hasResidue || CheckSymbol(_nameInput.value))
			{
				_ErrName.SetGoActive(bActive: true);
				return false;
			}
			return true;
		}

		private bool CheckAgePass()
		{
			if (int.TryParse(_ageInput.value, out _age) && _age >= 0)
			{
				return true;
			}
			_ageInput.value = SingletonBase<PlayerGeneral>.Instance.Age.ToString();
			_ageInput.label.text = _ageInput.value;
			BR.GSceneMgr.ShowConfirmMsg(930, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			return false;
		}

		private bool CheckNickNamePass()
		{
			if (_nickNameInput.hasResidue || CheckSymbol(_nickNameInput.value))
			{
				_ErrNickName.SetGoActive(bActive: true);
				return false;
			}
			return true;
		}

		private bool CheckIntroPass()
		{
			if (_introInput.hasResidue)
			{
				BR.GSceneMgr.ShowConfirmMsg(_introInput.ErrorCode, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return false;
			}
			return true;
		}

		public void CheckDataChanged()
		{
			if (GameRuntime.IsShuttingDown)
			{
				return;
			}
			if (int.TryParse(_ageInput.value, out _age))
			{
				if (_age < 0)
				{
					_age = SingletonBase<PlayerGeneral>.Instance.Age;
				}
			}
			else
			{
				_age = SingletonBase<PlayerGeneral>.Instance.Age;
			}
			_dataSaveBtn.gameObject.SetGoActive(((bool)SingletonBase<PlayerGeneral>.FInstanced && SingletonBase<PlayerGeneral>.Instance.ChangeNameCnt == 0 && _nameInput.label.text != SingletonBase<PlayerGeneral>.Instance.Name) || _age != SingletonBase<PlayerGeneral>.Instance.Age || _uiGenderMenu.GenderID != SingletonBase<PlayerGeneral>.Instance.Sex || _uiAreaMenu.AreaID != SingletonBase<PlayerGeneral>.Instance.Area || _nickNameInput.label.text != SingletonBase<PlayerGeneral>.Instance.TeamName || _introInput.label.text != SingletonBase<PlayerGeneral>.Instance.Context);
		}

		private bool HasLackFontSubmit(BRInput cInput)
		{
			if (!cInput)
			{
				return true;
			}
			string value = cInput.value;
			cInput.Submit();
			if (!cInput.value.Equals(value, StringComparison.Ordinal))
			{
				cInput.value = string.Empty;
				return true;
			}
			return false;
		}

		private void OnDataSaveClicked()
		{
			if (HasLackFontSubmit(_nameInput))
			{
				return;
			}
			_ageInput.Submit();
			if (HasLackFontSubmit(_nickNameInput))
			{
				return;
			}
			_introInput.Submit();
			if ((SingletonBase<PlayerGeneral>.Instance.ChangeNameCnt != 0 || CheckNamePass()) && CheckAgePass() && CheckNickNamePass() && CheckIntroPass())
			{
				if (SingletonBase<PlayerGeneral>.Instance.ChangeNameCnt == 0 && _nameInput.value != SingletonBase<PlayerGeneral>.Instance.Name)
				{
					BR.GSceneMgr.ShowConfirmCacelMsg(2000102, NameSubmitCallBack, null);
					_ErrName.SetGoActive(bActive: false);
				}
				if (_introInput.value != SingletonBase<PlayerGeneral>.Instance.Context)
				{
					string value = _introInput.value;
					_introInput.value = string.Empty;
					_introInput.label.text = value;
					_introInput.defaultText = value;
					SingletonBase<PlayerGeneral>.Instance.RequestServerSetContext(value);
				}
				if (_age != SingletonBase<PlayerGeneral>.Instance.Age || _uiGenderMenu.GenderID != SingletonBase<PlayerGeneral>.Instance.Sex || _uiAreaMenu.AreaID != SingletonBase<PlayerGeneral>.Instance.Area || _nickNameInput.value != SingletonBase<PlayerGeneral>.Instance.TeamName || _chooseIcon != SingletonBase<PlayerGeneral>.Instance.Icon)
				{
					SingletonBase<PlayerGeneral>.Instance.RequestServerSetPersonal((uint)_age, (uint)_uiGenderMenu.GenderID, (uint)_chooseIcon, (uint)_uiAreaMenu.AreaID, _nickNameInput.value);
					_ErrNickName.SetGoActive(bActive: false);
				}
			}
			CheckDataChanged();
		}

		public void ChangeIcon(int iconDesignID)
		{
			_chooseIcon = iconDesignID;
			SingletonBase<PlayerGeneral>.Instance.ShowIconSprite(_chooseIcon, _playerIcon);
			_dataSaveBtn.gameObject.SetGoActive(bActive: true);
		}

		private void NameSubmitCallBack(UnitSettingOption[] option)
		{
			string value = _nameInput.value;
			PlayerGeneral.CB_ChangeName = ChangeNameCallBack;
			SingletonBase<PlayerGeneral>.Instance.RequestServerChangeName(value);
			SingletonBase<PlayerGeneral>.Instance.Event.AddNotExistListener(1, CbHandleSyncCmd_Reply);
		}

		private void ChangeNameCallBack(List<uint> intargs, List<string> strargs)
		{
			if (intargs.Count != 1)
			{
				return;
			}
			uint num = intargs[0];
			if (num == 2)
			{
				BR.GSceneMgr.ShowConfirmMsg(147, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else if (strargs.Count == 2)
			{
				string text = strargs[0];
				if (text == string.Empty)
				{
					SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(95099);
				}
				else
				{
					_ErrName.SetGoActive(bActive: true);
				}
			}
		}

		private void CbHandleSyncCmd_Reply(GeneralEvent e)
		{
			ProfileSync();
		}
	}
}
