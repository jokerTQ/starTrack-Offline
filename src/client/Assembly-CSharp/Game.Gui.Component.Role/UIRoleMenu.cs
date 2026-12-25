using System.Collections.Generic;
using Game.Common;
using Game.Console.Role;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.Common.Dropdown;
using Game.Gui.Panel;
using Game.Gui.UIBasse;
using Game.Player.Common;
using Game.Player.Role;
using Game.Player.Session;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleMenu : UICustomListBase
	{
		private const float SET_LOCK_CD_TIME = 0.7f;

		[SerializeField]
		[Header("Setting")]
		private int _gridSpacing = 100;

		[SerializeField]
		private int _widthNum;

		[SerializeField]
		private int _highNum;

		[SerializeField]
		private bool _isShowEmptyField;

		[SerializeField]
		private bool _isRoleDraggable;

		[Header("UI")]
		[SerializeField]
		private UILabel _memberLabel;

		[SerializeField]
		private UIDropdown _dropdown;

		[SerializeField]
		private UISortOrder _sortOrder;

		[SerializeField]
		private UICheckBox _filterChecker;

		[SerializeField]
		private UIToggle _lockToggle;

		[SerializeField]
		private UIRoleSlotEvnetHandler _slotEvnetHandler;

		[SerializeField]
		private GameObject _selectedTip;

		[SerializeField]
		private GameObject[] _limitMainObj;

		[SerializeField]
		private UIGrid _spriteLimitElementGrid;

		[SerializeField]
		private UISprite _spriteLimitElement;

		[SerializeField]
		private UILabel _labelLimitLV;

		[SerializeField]
		private UIGrid _spriteLimitJobGrid;

		[SerializeField]
		private UITowerelectClassIcon _spriteLimitJob;

		private int _selectIndex;

		private bool _lockStatus;

		private float _finalsetLockTime;

		private UIRoleDataMng _uiRoleDataMng;

		private List<RoleData> Roles;

		private UIRolesMenuRule _defaultRule;

		private UIRoleRule _showRule;

		private Dictionary<string, bool> _oriLockStatus;

		private List<GameObject> _createObjs = new List<GameObject>();

		public int WidthNum
		{
			get
			{
				return _widthNum;
			}
			set
			{
				_widthNum = value;
			}
		}

		public int HighNum
		{
			get
			{
				return _highNum;
			}
			private set
			{
				_highNum = value;
			}
		}

		public bool LockStatus
		{
			get
			{
				return _lockStatus;
			}
			set
			{
				CheckAndSetLocked();
				if (_lockToggle != null)
				{
					_lockToggle.value = value;
				}
				_lockStatus = value;
			}
		}

		public int SelectIndex
		{
			get
			{
				return _selectIndex;
			}
			set
			{
				_selectIndex = value;
			}
		}

		public List<UIRoleData> UIRoleDataList => RoleDataMng.UIRoleDataPool;

		public List<UIRoleData> RoleDataShowList => RoleDataMng.UIRoleDatas;

		private int MaxColumn => Mathf.CeilToInt((float)RoleDataMng.UIRoleDatas.Count / (float)_widthNum);

		public bool ShowEmptyField => _isShowEmptyField;

		private UIRoleDataMng RoleDataMng
		{
			get
			{
				if (_uiRoleDataMng == null)
				{
					_uiRoleDataMng = new UIRoleDataMng();
					UpdateRoleData(MenuRoleRule);
				}
				return _uiRoleDataMng;
			}
		}

		public UIRoleRule MenuRoleRule
		{
			get
			{
				if (_showRule != null)
				{
					return _showRule;
				}
				if (_defaultRule == null)
				{
					_defaultRule = new UIRolesMenuRule();
				}
				return _defaultRule;
			}
		}

		public UIRoleSlotEvnetHandler RoleSlotHandler
		{
			get
			{
				if (!_slotEvnetHandler)
				{
					_slotEvnetHandler = GetComponent<UIRoleSlotEvnetHandler>();
				}
				return _slotEvnetHandler;
			}
		}

		private Dictionary<string, bool> OriLockStatus
		{
			get
			{
				if (_oriLockStatus == null)
				{
					_oriLockStatus = new Dictionary<string, bool>();
				}
				return _oriLockStatus;
			}
		}

		private void Awake()
		{
			if ((bool)_filterChecker)
			{
				_filterChecker.OnValueChange = OnFilterChange;
			}
			if ((bool)_dropdown)
			{
				_dropdown.OnSelectCb = OnDropdownSelect;
			}
			if ((bool)_sortOrder)
			{
				_sortOrder.OnClickCb = OnOrderChange;
			}
			if ((bool)_lockToggle)
			{
				_lockToggle.onChange.Add(new EventDelegate(UpdateClickStatus));
			}
		}

		private void Start()
		{
		}

		private void OnEnable()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(12, OnRoleExpand);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(5, SetLogisticsReceived);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(11, SetLockedReceived);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(2, OnRoleDataUpdate);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(1, OnRoleSync);
			SingletonBase<PlayerSession>.Instance.Event.AddNotExistListener(2, OnSessionLoggedInEvent);
			if (RoleSlotHandler != null)
			{
				RoleSlotHandler.AddEventListener(EventType.LongPress, SlotLongPress);
			}
		}

		private void OnDisable()
		{
			if (GameRuntime.IsShuttingDown)
			{
				return;
			}
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(12, OnRoleExpand);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(5, SetLogisticsReceived);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(11, SetLockedReceived);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(2, OnRoleDataUpdate);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(1, OnRoleSync);
			SingletonBase<PlayerSession>.Instance.Event.RemoveExistListener(2, OnSessionLoggedInEvent);
			if (RoleSlotHandler != null)
			{
				RoleSlotHandler.RemoveEventListener(EventType.LongPress, SlotLongPress);
			}
			if (_createObjs != null)
			{
				for (int i = 0; i < _createObjs.Count; i++)
				{
					_createObjs[i].SetGoActive(bActive: false);
					_createObjs[i].transform.parent = null;
					Object.Destroy(_createObjs[i]);
				}
				_createObjs.Clear();
			}
		}

		public void RefreshMenu(UIRoleRule roleRule = null, RoleData roleData = null, bool refresh = true)
		{
			scrollView.GetComponent<UIPanel>().SetRect(0f, 0f, _widthNum * _gridSpacing, _highNum * _gridSpacing);
			if (roleRule == null)
			{
				RoleSlotHandler.isSlotDraggable = false;
				SetFilterChecker(isShowAllRole: true, isShowCheckbox: false);
			}
			if (roleRule == null && roleData != null)
			{
				for (int i = 0; i < RoleDataMng.UIRoleDatas.Count; i++)
				{
					if (RoleDataMng.UIRoleDatas[i].Role.uid == roleData.uid)
					{
						RoleDataMng.UIRoleDatas[i].Role = roleData;
					}
				}
			}
			else
			{
				UpdateRoleData(roleRule);
				if ((bool)_dropdown && (bool)_sortOrder)
				{
					RoleDataMng.SortData((SortType)_dropdown.ID, _sortOrder.Descending);
				}
			}
			CheckAndSetLocked();
			SetOriginalLockStatus();
			if (refresh)
			{
				ShowData(MaxColumn, _highNum + 2);
				scrollView.ResetPosition();
				grid.Reposition();
			}
			else
			{
				for (int j = 0; j < itemList.Length; j++)
				{
					UIRoleMenuItem component = itemList[j].GetComponent<UIRoleMenuItem>();
					component.UpdateItem();
				}
			}
			SetEndlessTowerLimitShow();
			UpdateMemberLabel(SingletonBase<PlayerRole>.Instance.RolePool.Count, SingletonBase<PlayerRole>.Instance.MaxNumber);
		}

		public UIRoleData GetUIRoleData(string uid)
		{
			for (int i = 0; i < UIRoleDataList.Count; i++)
			{
				if (UIRoleDataList[i].Role.uid == uid)
				{
					return UIRoleDataList[i];
				}
			}
			return null;
		}

		public void CheckAndSetLocked()
		{
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			for (int i = 0; i < RoleDataShowList.Count; i++)
			{
				string uid = RoleDataShowList[i].Role.uid;
				bool locked = RoleDataShowList[i].Role.locked;
				if (OriLockStatus.ContainsKey(uid))
				{
					bool flag = OriLockStatus[uid];
					if (locked != flag)
					{
						dictionary.Add(uid, locked);
					}
				}
				else
				{
					dictionary.Add(uid, locked);
				}
			}
			if (dictionary.Count > 0)
			{
				SingletonBase<PlayerRole>.Instance.SetLocked(dictionary);
			}
		}

		public void SetOriginalLockStatus()
		{
			foreach (RoleData value in SingletonBase<PlayerRole>.Instance.RolePool.Values)
			{
				string uid = value.uid;
				bool locked = value.locked;
				if (OriLockStatus.ContainsKey(uid))
				{
					OriLockStatus[uid] = locked;
				}
				else
				{
					OriLockStatus.Add(uid, locked);
				}
			}
		}

		public void SetFilterChecker(bool isShowAllRole = false, bool isShowCheckbox = true)
		{
			if ((bool)_filterChecker)
			{
				_filterChecker.Value = isShowAllRole;
				RoleDataMng.IsShowAll = _filterChecker.Value;
				_filterChecker.gameObject.SetGoActive(isShowCheckbox);
			}
		}

		public void SetEndlessTowerLimitShow()
		{
			for (int i = 0; i < _limitMainObj.Length; i++)
			{
				if (_limitMainObj[i] != null)
				{
					_limitMainObj[i].SetActive(value: false);
				}
			}
			PanelRole panel = BR.GCorePanelMgr.GetPanel<PanelRole>("panel_role");
			if (panel == null || panel.RolePageType != UIRolePageType.Formation || PanelEndlessTower.LimitType <= 0 || !(_limitMainObj[PanelEndlessTower.LimitType - 1] != null) || PanelEndlessTower.LimitParams == null || PanelEndlessTower.LimitParams.Count <= 0)
			{
				return;
			}
			if (_createObjs != null)
			{
				for (int j = 0; j < _createObjs.Count; j++)
				{
					_createObjs[j].SetGoActive(bActive: false);
					_createObjs[j].transform.parent = null;
					Object.Destroy(_createObjs[j]);
				}
				_createObjs.Clear();
			}
			_limitMainObj[PanelEndlessTower.LimitType - 1].SetActive(value: true);
			switch (PanelEndlessTower.LimitType)
			{
			case 1:
				_labelLimitLV.text = string.Format(CommonUtil.GetText(200011705), PanelEndlessTower.LimitParams[0]);
				break;
			case 2:
			{
				_spriteLimitJob.SetClassIcon((ClassType)PanelEndlessTower.LimitParams[0]);
				bool flag2 = false;
				for (int l = 1; l < PanelEndlessTower.LimitParams.Count; l++)
				{
					flag2 = true;
					GameObject gameObject2 = Object.Instantiate(_spriteLimitJob.gameObject) as GameObject;
					gameObject2.transform.parent = _spriteLimitJobGrid.transform;
					gameObject2.transform.localScale = Vector3.one;
					gameObject2.GetComponent<UITowerelectClassIcon>().SetClassIcon((ClassType)PanelEndlessTower.LimitParams[l]);
					_createObjs.Add(gameObject2);
				}
				if (flag2)
				{
					_spriteLimitJobGrid.Reposition();
				}
				break;
			}
			case 3:
			{
				CommonUtil.SetElementSprite(_spriteLimitElement, (ElementType)PanelEndlessTower.LimitParams[0]);
				bool flag = false;
				for (int k = 1; k < PanelEndlessTower.LimitParams.Count; k++)
				{
					flag = true;
					GameObject gameObject = Object.Instantiate(_spriteLimitElement.gameObject) as GameObject;
					gameObject.transform.parent = _spriteLimitElementGrid.transform;
					gameObject.transform.localScale = Vector3.one;
					CommonUtil.SetElementSprite(gameObject.GetComponent<UISprite>(), (ElementType)PanelEndlessTower.LimitParams[k]);
					_createObjs.Add(gameObject);
				}
				if (flag)
				{
					_spriteLimitElementGrid.Reposition();
				}
				break;
			}
			}
		}

		private void UpdateRoleData(UIRoleRule roleRule = null)
		{
			if (Roles == null)
			{
				Roles = new List<RoleData>();
			}
			else
			{
				Roles.Clear();
			}
			foreach (KeyValuePair<int, RoleData> item in SingletonBase<PlayerRole>.Instance.RolePool)
			{
				RoleData value = item.Value;
				if (!SingletonBase<PlayerRole>.Instance.IsRoleInNowTeamStarter(value))
				{
					value.ResetSupAddValue();
				}
				Roles.Add(value);
			}
			if (MenuRoleRule != roleRule)
			{
				_showRule = roleRule;
			}
			RoleDataMng.Init(Roles, MenuRoleRule);
			UpdateMemberLabel(SingletonBase<PlayerRole>.Instance.RolePool.Count, SingletonBase<PlayerRole>.Instance.MaxNumber);
		}

		private List<RoleData> GetDesignRoles()
		{
			List<RoleData> list = new List<RoleData>();
			foreach (R_DesignRoleRow value in RTDesignUtil.RoleForm.Rows.Values)
			{
				if (value.Faction == 0)
				{
					R_DesignLevelRow row = RTDesignUtil.LevelForm.GetRow(value.LevelGroup);
					RoleData item = SingletonBase<PlayerRole>.Instance.CreateDummyRole(value.Id, row.LvMin);
					list.Add(item);
				}
			}
			return list;
		}

		private void UpdateMemberLabel(int current, int max)
		{
			if ((bool)_memberLabel)
			{
				_memberLabel.text = $"{current}/{max}";
			}
		}

		public void ChangeRoleLockStatus(UIRoleSlot roleSlot)
		{
			if (!(roleSlot == null) && roleSlot.UIRole != null && roleSlot.UIRole.Role != null && !(Time.realtimeSinceStartup - _finalsetLockTime < 0.7f))
			{
				_finalsetLockTime = Time.realtimeSinceStartup;
				roleSlot.UIRole.Role.locked = !roleSlot.UIRole.Role.locked;
				RefreshMenu(MenuRoleRule, roleSlot.UIRole.Role, refresh: false);
			}
		}

		public void ShowCharInfo(UIRoleSlot roleSlot)
		{
			if (roleSlot == null || roleSlot.UIRole == null || roleSlot.UIRole.Role == null)
			{
				return;
			}
			List<RoleData> roleDataList = Roles;
			int index = -1;
			for (int i = 0; i < roleDataList.Count; i++)
			{
				if (roleDataList[i] == roleSlot.UIRole.Role)
				{
					index = i;
				}
			}
			if (index == -1)
			{
				Log.Warn("Unexpected index to show character information");
				return;
			}
			PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, delegate
			{
				PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
				panel.SetRoleList(roleDataList, index, DisplayType.Normal);
			});
		}

		private void SlotLongPress(UIRoleSlot roleSlot)
		{
			if (LockStatus)
			{
				ChangeRoleLockStatus(roleSlot);
			}
			else
			{
				ShowCharInfo(roleSlot);
			}
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			UIRoleMenuItem component = scrollViewItem.GetComponent<UIRoleMenuItem>();
			component.SetItem(idx);
		}

		private void OnRoleExpand(RoleEvent e)
		{
			UpdateMemberLabel(SingletonBase<PlayerRole>.Instance.RolePool.Count, SingletonBase<PlayerRole>.Instance.MaxNumber);
		}

		private void SetLogisticsReceived(RoleEvent e)
		{
			RefreshMenu(MenuRoleRule, null, refresh: false);
		}

		private void OnRoleDataUpdate(RoleEvent evt)
		{
			RefreshMenu(MenuRoleRule, null, refresh: false);
		}

		private void OnRoleSync(RoleEvent evt)
		{
			RefreshMenu(MenuRoleRule, null, refresh: false);
		}

		private void SetLockedReceived(RoleEvent evt)
		{
			RefreshMenu(MenuRoleRule, null, refresh: false);
		}

		private void OnSessionLoggedInEvent(SessionEvent e)
		{
			RefreshMenu(MenuRoleRule, null, refresh: false);
		}

		private void OnFilterChange()
		{
			if ((bool)_filterChecker)
			{
				RoleDataMng.IsShowAll = _filterChecker.Value;
			}
			RefreshMenu(MenuRoleRule);
		}

		private void OnDropdownSelect(int value)
		{
			RefreshMenu(MenuRoleRule);
		}

		private void OnOrderChange(bool value)
		{
			RefreshMenu(MenuRoleRule);
		}

		private void UpdateClickStatus()
		{
			LockStatus = _lockToggle.value;
		}
	}
}
