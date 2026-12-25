#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.BracerGuild.Transmute;
using Game.Gui.Component.Role;
using Game.Gui.Component.Role.Rule;
using Game.Gui.Component.ToolTip;
using Game.Gui.Panel;
using Game.Item;
using Game.Player.Backpack;
using Game.Player.Common;
using Game.Player.Currency;
using Game.Player.Role;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild.EquipmentUpgrade
{
	public class UIEquipmentUpgrade : MonoBehaviour
	{
		private const int UPGRADE_DONE_TEXT_ID = 1191;

		private const int MAX_UPGRADE_TEXT_ID = 1192;

		private const int RARITY_REQUIREMENT_TEXT_ID = 1193;

		private const int EQ_COST_TO_WEAR = 2000901;

		private const int SHOW_WEAR_EQ_COST_TIMES = 2000902;

		private const int UNWEAR_EQ_WHEN_NO_TIMES = 2000903;

		private const int SHOW_SWITCH_EQ_COST_TIMES = 2000904;

		private const int WEAR_MASTER_WEAPON = 2001127;

		private const int WEAR_EQ_COST_ITEM_ID = 100;

		private const int WEAR_EQ_COST_ITEM_AMOUNT = 1;

		private const int WEAR_EQ_COST_BC = 50;

		private const int WEAR_EQ_NOT_FIT_WARN = 245;

		private const int RESERVE_EQUIPPED_TIMES = 2001002;

		[SerializeField]
		private PanelEquipmentUpgrade PanelParent;

		[SerializeField]
		private UIButton _equipment;

		[SerializeField]
		private UIButton _upgrade;

		[SerializeField]
		private UIButton _transmute;

		[SerializeField]
		private UIButton _upgradeWeapon;

		[SerializeField]
		private UIButton _upgradeArmor;

		[SerializeField]
		private UIButton _eqWeapon;

		[SerializeField]
		private UIButton _eqArmor;

		[SerializeField]
		private UIButton _eqBoots;

		[SerializeField]
		private UIButton _eqAccessory;

		[SerializeField]
		private UIButton _btnUpgrade;

		[SerializeField]
		private UIButton _btnUnwear;

		[SerializeField]
		private UIButton _btnWear;

		[SerializeField]
		private UIEquipmentInfo _beforeItem;

		[SerializeField]
		private UIEquipmentInfo _afterItem;

		[SerializeField]
		private UILabel _beforeEqInfo;

		[SerializeField]
		private UILabel _afterEqInfo;

		[SerializeField]
		private UIEquipmentCharInfo _uiEquipmentCharifo;

		[SerializeField]
		private List<ItemView> _unwearEqList;

		[SerializeField]
		private List<UIToolTipNotifier> _unwearEqListNotMasterToolTip;

		[SerializeField]
		private List<UIToolTipNotifier> _unwearEqListNotFitToolTip;

		[SerializeField]
		private UISprite[] _itemHighLight;

		[SerializeField]
		private UIButton _eqNextPage;

		[SerializeField]
		private UIButton _eqPrevPage;

		[SerializeField]
		private UILabel _eqPageText;

		[SerializeField]
		private UIEquipmentUpgradeCost _uiEquipmentUpgradeCost;

		[SerializeField]
		private UIRoleTeamMenu _teamMenu;

		[SerializeField]
		private UILabel _upgradeEffectText;

		[SerializeField]
		private UILabel _maxUpgradeText;

		[SerializeField]
		private UILabel _rarityRequirementText;

		[SerializeField]
		private GameObject _beforeEqNotMasterNotify;

		[SerializeField]
		private GameObject _afterEqNotMasterNotify;

		[SerializeField]
		private GameObject _upgradeNotify;

		[SerializeField]
		private TweenAlpha _taUpgradeCost;

		[SerializeField]
		private TweenAlpha _taSelectItem;

		[SerializeField]
		private TweenPosition _tpUpgradeCost;

		[SerializeField]
		private TweenPosition _tpSelectItem;

		[SerializeField]
		private TweenAlpha _openTransmute;

		[SerializeField]
		private TweenAlpha _exitTransmute;

		[SerializeField]
		private UIPlayTween _upgradeCostTw;

		[SerializeField]
		private UIPlayTween _selectItemTw;

		[SerializeField]
		private GameObject _autoUpgradeBtn;

		[SerializeField]
		private UIEquipmentAutoUpgradeCost _uiEquipmentAutoUpgradeCost;

		private RoleData _selectRole;

		private ItemView _selectItem;

		private EquipmentType _nowEquipmentType;

		private EquipmentItemType _nowEquipmentItemType;

		private GameObject _tempItem;

		private bool _isUpgrade;

		private bool _upgradeEnable;

		private int _eqPage;

		private UIPlayTween[] _tws;

		private TeamMenuRule _teamMenuRule = new EquipmentUpgradeTeamMenuRole();

		private TeamBarRule _teamBarRule = new EquipmentUpgradeTeamBarRule();

		private Queue<string> _upgradeEffectQueue = new Queue<string>();

		private bool _waitRpc;

		[HideInInspector]
		public RoleData showRoleData;

		public RoleData Role
		{
			get
			{
				return _selectRole;
			}
			set
			{
				_selectRole = value;
			}
		}

		public GameObject TempItem
		{
			get
			{
				return _tempItem;
			}
			set
			{
				_tempItem = value;
			}
		}

		private void Awake()
		{
			_tws = _upgradeWeapon.GetComponents<UIPlayTween>();
			_maxUpgradeText.text = CommonUtil.GetText(1192);
			_maxUpgradeText.gameObject.SetGoActive(bActive: false);
			UIEventListener.Get(_autoUpgradeBtn).onClick = AutoUpgrade;
		}

		private void Start()
		{
			EventDelegate.Add(_upgrade.onClick, OpenUpgrade);
			EventDelegate.Add(_equipment.onClick, OpenEq);
			EventDelegate.Add(_transmute.onClick, OpenTransmute);
			EventDelegate.Add(_upgradeWeapon.onClick, OpenUpgradeWeapon);
			EventDelegate.Add(_upgradeArmor.onClick, OpenUpgradeArmor);
			EventDelegate.Add(_eqWeapon.onClick, OpenEqWeapon);
			EventDelegate.Add(_eqArmor.onClick, OpenEqArmor);
			EventDelegate.Add(_eqBoots.onClick, OpenEqBoots);
			EventDelegate.Add(_eqAccessory.onClick, OpenEqAccessory);
			EventDelegate.Add(_btnUpgrade.onClick, ClickUpgrade);
			EventDelegate.Add(_btnUnwear.onClick, RemoveEq);
			EventDelegate.Add(_eqNextPage.onClick, EqPageNext);
			EventDelegate.Add(_eqPrevPage.onClick, EqPagePrev);
			_btnWear.GetComponent<UIEventListener>().onClick = DoEquip;
		}

		private void OnEnable()
		{
			_exitTransmute.PlayForward();
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, OnBalanceChange);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(4, OnUpgradeDone);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnBackpackChange);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(3, OnWearEquipmentDone);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(2, OnRoleUpdte);
			Reset();
			_teamMenu.IsUpdateRole = true;
			_teamMenu.SetRule(_teamMenuRule, _teamBarRule);
			_teamMenu.Event.AddNotExistListener(6, OnRoleUpdatedEvent);
			_teamMenu.Event.AddNotExistListener(3, OnRoleSelectedEvent);
			_teamMenu.Event.AddNotExistListener(4, OnRoleHoveredInEvent);
			_teamMenu.Event.AddNotExistListener(5, OnRoleHoveredOutEvent);
			if (showRoleData != null)
			{
				_teamMenu.CurrentRole = showRoleData;
				showRoleData = null;
			}
			InitRoleSelected(_teamMenu.CurrentRole);
			OpenEq();
			BR.GSwipeMgr.RegisterSwipeObject(_selectItemTw.gameObject, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(_selectItemTw.gameObject, DragGuesture.Down, EqPagePrev);
			BR.GSwipeMgr.SetSwipeEvent(_selectItemTw.gameObject, DragGuesture.Up, EqPageNext);
			_uiEquipmentAutoUpgradeCost.ClosePanel(null);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, OnBalanceChange);
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(4, OnUpgradeDone);
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnBackpackChange);
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(2, OnRoleUpdte);
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(3, OnWearEquipmentDone);
				_teamMenu.Event.RemoveExistListener(6, OnRoleUpdatedEvent);
				_teamMenu.Event.RemoveExistListener(3, OnRoleSelectedEvent);
				_teamMenu.Event.RemoveExistListener(4, OnRoleHoveredInEvent);
				_teamMenu.Event.RemoveExistListener(5, OnRoleHoveredOutEvent);
				BR.GSwipeMgr.UnRegisterSwipeObject(_selectItemTw.gameObject);
			}
		}

		public void Reset()
		{
			_nowEquipmentItemType = EquipmentItemType.Weapon;
			_upgrade.GetComponent<UIToggle>().Set(state: false);
			_upgradeWeapon.GetComponent<UIToggle>().Set(state: true);
			_upgradeArmor.GetComponent<UIToggle>().Set(state: false);
			_equipment.GetComponent<UIToggle>().Set(state: true);
			_eqWeapon.GetComponent<UIToggle>().Set(state: true);
			_eqArmor.GetComponent<UIToggle>().Set(state: false);
			_eqBoots.GetComponent<UIToggle>().Set(state: false);
			_eqAccessory.GetComponent<UIToggle>().Set(state: false);
			_upgradeEnable = false;
			if (_tws.Length > 0)
			{
				for (int i = 0; i < _tws.Length; i++)
				{
					_tws[i].Play(forward: true);
				}
			}
		}

		private void InitRoleSelected(RoleData role)
		{
			_selectRole = role;
			if (_selectRole != null && !SingletonBase<PlayerRole>.Instance.HasRole(_selectRole.uid))
			{
				_selectRole = null;
			}
		}

		private void OnRoleSelected(RoleData role)
		{
			_selectRole = role;
			if (_selectRole != null)
			{
				SetUpgradeInfo();
			}
		}

		private void OnRoleUpdatedEvent(UIRoleTeamMenuEvent e)
		{
			UpdateRole();
		}

		private void OnRoleSelectedEvent(UIRoleTeamMenuEvent e)
		{
			OnRoleSelected(_teamMenu.CurrentRole);
		}

		private void OnRoleHoveredInEvent(UIRoleTeamMenuEvent e)
		{
			OnRoleSelected(e.HoverRole);
		}

		private void OnRoleHoveredOutEvent(UIRoleTeamMenuEvent e)
		{
			OnRoleSelected(_teamMenu.CurrentRole);
		}

		private void UpdateRole()
		{
			OnRoleSelected(_teamMenu.CurrentRole);
		}

		private void OpenUpgrade()
		{
			_isUpgrade = true;
			_equipment.GetComponent<UIToggle>().Set(state: false);
			_upgrade.GetComponent<UIToggle>().Set(state: true);
			_transmute.GetComponent<UIToggle>().Set(state: false);
			_upgradeWeapon.GetComponent<UIToggle>().Set(state: true);
			_upgradeArmor.GetComponent<UIToggle>().Set(state: false);
			SetUpgradeInfo();
			OpenUpgradeWeapon();
			_selectItemTw.Play(forward: false);
			_upgradeCostTw.Play(forward: true);
			_autoUpgradeBtn.SetGoActive(RTDesignUtil.SystemSwitcherForm.IsAutoUpgradeOn());
		}

		private void OpenEq()
		{
			_isUpgrade = false;
			_equipment.GetComponent<UIToggle>().Set(state: true);
			_upgrade.GetComponent<UIToggle>().Set(state: false);
			_transmute.GetComponent<UIToggle>().Set(state: false);
			_eqWeapon.GetComponent<UIToggle>().Set(state: true);
			_eqArmor.GetComponent<UIToggle>().Set(state: false);
			_eqBoots.GetComponent<UIToggle>().Set(state: false);
			_eqAccessory.GetComponent<UIToggle>().Set(state: false);
			SetUpgradeInfo();
			OpenEqWeapon();
			_selectItemTw.Play(forward: true);
			_upgradeCostTw.Play(forward: false);
			_autoUpgradeBtn.SetGoActive(bActive: false);
		}

		private void CbEnterTransmute(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			if (resException == null)
			{
				BR.GCorePanelMgr.GetPanel<PanelTransmute>().EnterUpgrade(TransmuteType.Equipment, CbExitTransmute);
				_openTransmute.PlayForward();
			}
		}

		private void CbExitTransmute()
		{
			_exitTransmute.PlayForward();
			OpenEq();
		}

		private void OpenTransmute()
		{
			PanelUtil.LaunchPanel("panel_transmute", PanelAnchor.Center, CbEnterTransmute, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void ShowEq()
		{
			if (!IsUpgrade())
			{
				_eqPage = 1;
				ShowWearEq();
				ShowUnwearEq();
			}
		}

		private void OpenUpgradeWeapon()
		{
			if (_nowEquipmentType != 0)
			{
				_nowEquipmentType = EquipmentType.Weapon;
				SetUpgradeInfo();
				_tempItem = null;
			}
		}

		private void OpenUpgradeArmor()
		{
			if (_nowEquipmentType != EquipmentType.Armor)
			{
				_nowEquipmentType = EquipmentType.Armor;
				SetUpgradeInfo();
				_tempItem = null;
			}
		}

		private void OpenEqWeapon()
		{
			if (_nowEquipmentItemType != EquipmentItemType.Weapon)
			{
				_nowEquipmentItemType = EquipmentItemType.Weapon;
				ShowEq();
				_tempItem = null;
			}
		}

		private void OpenEqArmor()
		{
			if (_nowEquipmentItemType != EquipmentItemType.Armor)
			{
				_nowEquipmentItemType = EquipmentItemType.Armor;
				ShowEq();
				_tempItem = null;
			}
		}

		private void OpenEqBoots()
		{
			if (_nowEquipmentItemType != EquipmentItemType.Boots)
			{
				_nowEquipmentItemType = EquipmentItemType.Boots;
				ShowEq();
				_tempItem = null;
			}
		}

		private void OpenEqAccessory()
		{
			if (_nowEquipmentItemType != EquipmentItemType.Jewelry)
			{
				_nowEquipmentItemType = EquipmentItemType.Jewelry;
				ShowEq();
				_tempItem = null;
			}
		}

		private void ClickUpgrade()
		{
			if (_upgradeEnable && IsUpgrade())
			{
				RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_selectRole.uid);
				if (role != null && IsUpgradeValid())
				{
					SingletonBase<PlayerBackpack>.Instance.SendUpgradeEquipmentReq(_selectRole.uid, _nowEquipmentType, 1);
				}
			}
		}

		private bool IsUpgradeValid()
		{
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_selectRole.uid);
			if (role == null)
			{
				return false;
			}
			if (role.GetEquipUpgrade(_nowEquipmentType) == 0)
			{
				return false;
			}
			return true;
		}

		private void OnBalanceChange(CurrencyEvent evt)
		{
			SetUpgradeInfo();
		}

		public void SetUpgradeInfo()
		{
			if (_selectRole == null)
			{
				Debug.LogError("return");
				return;
			}
			ResetCost();
			SetUpgradeCost();
			SetUpgradeEqInfo();
			SetUpgradeCharInfo();
			CheckUpgrade();
			CheckUpgradeEnabld();
			ShowEq();
		}

		private void SetUpgradeCost()
		{
			_maxUpgradeText.gameObject.SetGoActive(bActive: false);
			if (!IsUpgrade() || _selectRole == null)
			{
				return;
			}
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_selectRole.uid);
			if (role == null)
			{
				return;
			}
			int equipUpgrade = role.GetEquipUpgrade(_nowEquipmentType);
			if (equipUpgrade != 0)
			{
				if (RTDesignUtil.UpgradeForm.HasRow(equipUpgrade))
				{
					R_DesignUpgradeRow row = RTDesignUtil.UpgradeForm.GetRow(equipUpgrade);
					_uiEquipmentUpgradeCost.SetCostInfo(row.Cost);
					_maxUpgradeText.gameObject.SetGoActive(bActive: false);
				}
				else
				{
					Debug.LogError("no upgrade id:" + equipUpgrade);
					_maxUpgradeText.gameObject.SetGoActive(bActive: true);
					_uiEquipmentUpgradeCost.HideCostInfo();
				}
			}
			else
			{
				_maxUpgradeText.gameObject.SetGoActive(bActive: true);
				_uiEquipmentUpgradeCost.HideCostInfo();
			}
		}

		private void ResetCost()
		{
			_upgradeEnable = true;
		}

		private bool IsUpgrade()
		{
			return _isUpgrade;
		}

		private void SetEqInfo(UILabel info, int itemId, EquipmentItem eq = null)
		{
			if (itemId == 0)
			{
				info.gameObject.SetGoActive(bActive: false);
				return;
			}
			int param = RTDesignUtil.ItemForm.GetRow(itemId).Param1;
			int @class = RTDesignUtil.ItemForm.GetRow(itemId).Class;
			int mainType = RTDesignUtil.EquipmentForm.GetRow(param).MainType;
			int subType = RTDesignUtil.EquipmentForm.GetRow(param).SubType;
			if (mainType == 4)
			{
				info.gameObject.SetGoActive(bActive: false);
				return;
			}
			if (@class == 4)
			{
				info.gameObject.SetGoActive(bActive: false);
				return;
			}
			if (eq == null)
			{
				info.gameObject.SetGoActive(bActive: false);
				return;
			}
			string empty = string.Empty;
			info.text = string.Format(arg1: (eq.EquippedTimes != -1) ? eq.EquippedTimes.ToString() : "∞", format: CommonUtil.GetText(2001002), arg0: CommonUtil.GetText(2001100 + subType));
			info.gameObject.SetGoActive(bActive: true);
		}

		private void SetUpgradeEqInfo()
		{
			if (!IsUpgrade() || _selectRole == null)
			{
				return;
			}
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_selectRole.uid);
			if (role == null)
			{
				return;
			}
			int equipment = role.GetEquipment(_nowEquipmentType);
			int equipmentLv = role.GetEquipmentLv(_nowEquipmentType);
			_beforeItem.Set(equipment, equipmentLv);
			_beforeItem.gameObject.SetGoActive(bActive: true);
			if (role.IsEquipmentLvMax(_nowEquipmentType))
			{
				int nextEquipmentId = SingletonBase<PlayerBackpack>.Instance.GetNextEquipmentId(equipment);
				_afterItem.Set(nextEquipmentId);
				if (nextEquipmentId == 0)
				{
					_upgradeEnable = false;
					_afterItem.gameObject.SetGoActive(bActive: false);
				}
				else
				{
					_afterItem.gameObject.SetGoActive(bActive: true);
				}
			}
			else
			{
				_afterItem.Set(equipment, equipmentLv + 1);
				_afterItem.gameObject.SetGoActive(bActive: true);
			}
			SetEqInfo(_beforeEqInfo, 0);
			SetEqInfo(_afterEqInfo, 0);
			CheckEquipNoFit(_beforeEqNotMasterNotify, 0);
			CheckEquipNoFit(_afterEqNotMasterNotify, 0);
		}

		private void SetUpgradeCharInfo()
		{
			if (IsUpgrade())
			{
				_uiEquipmentCharifo.SetRole(_selectRole, _nowEquipmentType);
				int equipment = _selectRole.GetEquipment(_nowEquipmentType);
				int eqNextLv = GetEqNextLv(_nowEquipmentType);
				int newitemID = equipment;
				if (eqNextLv == 0)
				{
					newitemID = SingletonBase<PlayerBackpack>.Instance.GetNextEquipmentId(equipment);
				}
				_uiEquipmentCharifo.SetItem(newitemID, eqNextLv);
			}
			else
			{
				_uiEquipmentCharifo.SetRole(_selectRole, _nowEquipmentItemType);
			}
		}

		private int GetEqNextLv(EquipmentType type)
		{
			if (_selectRole.IsEquipmentLvMax(type))
			{
				return 0;
			}
			return _selectRole.GetEquipmentLv(type) + 1;
		}

		private void CheckUpgradeEnabld()
		{
			_btnUpgrade.isEnabled = _upgradeEnable;
			_autoUpgradeBtn.GetComponent<UIButton>().isEnabled = _upgradeEnable;
		}

		private void CheckUpgradeNotif()
		{
			_upgradeNotify.SetGoActive(_upgradeEnable);
		}

		private void CheckUpgrade()
		{
			if (_selectRole != null)
			{
				CheckCondition();
				CheckCurrencyEnough();
				CheckItemEnough();
				CheckRarityRequirement();
				CheckNextUpgradeId();
				CheckUpgradeNotif();
			}
		}

		private void CheckCondition()
		{
			if (!_upgradeEnable)
			{
				return;
			}
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_selectRole.uid);
			if (role != null)
			{
				int equipUpgrade = role.GetEquipUpgrade(_nowEquipmentType);
				if (equipUpgrade == 0)
				{
					_upgradeEnable = false;
				}
				else if (!SingletonBase<UpgradeHandler>.Instance.IsConditionPass(equipUpgrade, _selectRole))
				{
					_upgradeEnable = false;
				}
			}
		}

		private void CheckCurrencyEnough()
		{
			if (!_upgradeEnable)
			{
				return;
			}
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_selectRole.uid);
			if (role != null)
			{
				int equipUpgrade = role.GetEquipUpgrade(_nowEquipmentType);
				if (equipUpgrade == 0)
				{
					Log.Debug("no upgrade id");
					_upgradeEnable = false;
				}
				else if (!SingletonBase<UpgradeHandler>.Instance.IsCurrencyEnough(equipUpgrade))
				{
					Log.Debug("currency not enough");
					_upgradeEnable = false;
				}
			}
		}

		private void CheckItemEnough()
		{
			if (!_upgradeEnable)
			{
				return;
			}
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_selectRole.uid);
			if (role != null)
			{
				int equipUpgrade = role.GetEquipUpgrade(_nowEquipmentType);
				bool flag = SingletonBase<UpgradeHandler>.Instance.IsItemEnough(equipUpgrade);
				if (equipUpgrade == 0)
				{
					Log.Debug("no upgrade id");
					_upgradeEnable = false;
				}
				else if (!flag)
				{
					Log.Debug("item not enough");
					_upgradeEnable = false;
				}
			}
		}

		private void ShowRarityRequirement(int nextEqItemId)
		{
			string text = CommonUtil.GetText(1193);
			int upgradeRarityRequirement = RTDesignUtil.EquipmentForm.GetRow(nextEqItemId).UpgradeRarityRequirement;
			_rarityRequirementText.text = string.Format(text, upgradeRarityRequirement);
			_rarityRequirementText.gameObject.SetGoActive(bActive: true);
		}

		private void CheckRarityRequirement()
		{
			_rarityRequirementText.gameObject.SetGoActive(bActive: false);
			if (!_upgradeEnable)
			{
				return;
			}
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_selectRole.uid);
			if (role != null && role.IsEquipmentLvMax(_nowEquipmentType))
			{
				int equipment = role.GetEquipment(_nowEquipmentType);
				int nextEquipmentId = SingletonBase<PlayerBackpack>.Instance.GetNextEquipmentId(equipment);
				int upgradeRarityRequirement = RTDesignUtil.EquipmentForm.GetRow(nextEquipmentId).UpgradeRarityRequirement;
				if (upgradeRarityRequirement != 0 && role.Rarity < upgradeRarityRequirement)
				{
					ShowRarityRequirement(nextEquipmentId);
					_upgradeEnable = false;
				}
			}
		}

		private void CheckNextUpgradeId()
		{
			if (_selectRole == null)
			{
				return;
			}
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_selectRole.uid);
			if (role != null && role.IsEquipmentLvMax(_nowEquipmentType))
			{
				int equipment = role.GetEquipment(_nowEquipmentType);
				if (SingletonBase<PlayerBackpack>.Instance.GetNextEquipmentId(equipment) == 0)
				{
					_upgradeEnable = false;
				}
			}
		}

		private void OnUpgradeDone(BackpackEvent evt)
		{
			ResetCost();
			SetUpgradeCost();
			CheckUpgrade();
			CheckUpgradeEnabld();
			StartPlayUpgradeEffect();
		}

		private void UpdateSelectRoleData()
		{
			foreach (RoleData value in SingletonBase<PlayerRole>.Instance.RolePool.Values)
			{
				if (value.uid == _selectRole.uid)
				{
					_selectRole = value;
					break;
				}
			}
		}

		private void OnBackpackChange(BackpackEvent evt)
		{
			SetUpgradeInfo();
		}

		private void OnRoleUpdte(RoleEvent evt)
		{
			UpdateSelectRoleData();
			SetUpgradeEqInfo();
			ShowWearEq();
			SetUpgradeCharInfo();
		}

		private void OnWearEquipmentDone(BackpackEvent evt)
		{
			_waitRpc = false;
		}

		public void StartPlayUpgradeEffect()
		{
			Timing.KillCoroutines(GetInstanceID());
			AddUpgradeEqInfoToQueue();
			Timing.RunCoroutine(PlayUpgradeEffect(), GetInstanceID());
		}

		private IEnumerator<float> PlayUpgradeEffect()
		{
			while (_upgradeEffectQueue.Count > 0)
			{
				_upgradeEffectText.text = _upgradeEffectQueue.Dequeue();
				PanelParent.PlayUpgradeEffect(forward: true);
				yield return Timing.WaitForSeconds(1f);
			}
		}

		private void AddUpgradeEqInfoToQueue()
		{
			if (_selectRole != null)
			{
				_upgradeEffectQueue.Clear();
				string text = RTDesignUtil.TextForm.GetRow(1191).Text;
				_upgradeEffectQueue.Enqueue(text);
			}
		}

		private void ResetHighLight()
		{
			for (int i = 0; i < _itemHighLight.Length; i++)
			{
				_itemHighLight[i].alpha = 0f;
			}
		}

		private bool CheckEquipNoFit(GameObject notify, int itemId, bool isNotFit = true)
		{
			bool flag = false;
			if (itemId != 0)
			{
				if (_nowEquipmentItemType == EquipmentItemType.Weapon)
				{
					if (!_selectRole.IsMasterWeapon(itemId))
					{
						flag = true;
					}
				}
				else if (_nowEquipmentItemType == EquipmentItemType.Armor && !_selectRole.IsMasterArmor(itemId))
				{
					flag = true;
				}
			}
			if (!isNotFit)
			{
				flag = !flag;
			}
			if ((bool)notify)
			{
				notify.SetGoActive(flag);
			}
			return flag;
		}

		private void ShowWearEq()
		{
			if (IsUpgrade() || _selectRole == null)
			{
				return;
			}
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_selectRole.uid);
			if (role != null)
			{
				EquipmentItem equipmentItem = role.GetEquipmentItem(_nowEquipmentItemType);
				ItemStruct itemStruct;
				if (equipmentItem != null)
				{
					itemStruct = equipmentItem.GetItem();
					itemStruct.Id = equipmentItem.Id;
					_beforeItem.GetComponent<ItemView>().SetItem(itemStruct, equipmentItem.Lv);
				}
				else
				{
					itemStruct = new ItemStruct();
					itemStruct.Id = 0;
					_beforeItem.GetComponent<ItemView>().SetItem(itemStruct);
				}
				_beforeItem.gameObject.SetGoActive(bActive: true);
				CheckEquipNoFit(_beforeEqNotMasterNotify, itemStruct.Id);
				SetEqInfo(_beforeEqInfo, itemStruct.Id, equipmentItem);
				ItemStruct itemStruct2 = new ItemStruct();
				itemStruct2.Id = 0;
				_afterItem.GetComponent<ItemView>().SetItem(itemStruct2);
				_afterItem.gameObject.SetGoActive(bActive: true);
				_maxUpgradeText.gameObject.SetGoActive(bActive: false);
				_uiEquipmentCharifo.SetRole(role, _nowEquipmentItemType);
				CheckEquipNoFit(_afterEqNotMasterNotify, itemStruct2.Id);
				SetEqInfo(_afterEqInfo, itemStruct2.Id);
			}
		}

		private bool CheckNotMasterEqToolTip(ItemStruct item, UIToolTipNotifier toolTip)
		{
			EquipmentItem equipmentItem = new EquipmentItem(item);
			if (!_selectRole.IsDedicated(equipmentItem))
			{
				int roleGroup = MasterEqGetRoleGroup(equipmentItem);
				string value = RoleGroupGetRoleName(roleGroup);
				if (toolTip.ContentSetting.ParamSettings == null)
				{
					toolTip.ContentSetting.ParamSettings = new List<ToolTipParamSetting>();
				}
				else
				{
					toolTip.ContentSetting.ParamSettings.Clear();
				}
				ToolTipParamSetting toolTipParamSetting = new ToolTipParamSetting();
				toolTipParamSetting.Value = value;
				toolTipParamSetting.Type = ToolTipTextParamType.Customize;
				toolTip.ContentSetting.ParamSettings.Add(toolTipParamSetting);
				toolTip.gameObject.SetGoActive(bActive: true);
				return true;
			}
			toolTip.gameObject.SetGoActive(bActive: false);
			return false;
		}

		private void ShowUnwearEq()
		{
			ResetHighLight();
			if (IsUpgrade())
			{
				return;
			}
			List<ItemStruct> eqList = GetEqList(_nowEquipmentItemType);
			if (eqList == null)
			{
				return;
			}
			int count = eqList.Count;
			int count2 = _unwearEqList.Count;
			int num = 0;
			ItemView itemView = null;
			ItemStruct itemStruct = null;
			UIToolTipNotifier uIToolTipNotifier = null;
			UIToolTipNotifier uIToolTipNotifier2 = null;
			bool flag = false;
			for (int i = 0; i < count2; i++)
			{
				num = (_eqPage - 1) * count2 + i;
				itemView = _unwearEqList[i];
				uIToolTipNotifier = _unwearEqListNotMasterToolTip[i];
				uIToolTipNotifier2 = _unwearEqListNotFitToolTip[i];
				if (num < count)
				{
					itemStruct = eqList[num];
					itemView.SetItem(itemStruct);
					itemView.GetComponent<UIEventListener>().onClick = SelectItem;
					itemView.gameObject.SetGoActive(bActive: true);
					if (CheckNotMasterEqToolTip(itemStruct, uIToolTipNotifier))
					{
						uIToolTipNotifier2.gameObject.SetGoActive(bActive: false);
					}
					else
					{
						CheckEquipNoFit(uIToolTipNotifier2.gameObject, itemStruct.Id, isNotFit: false);
					}
				}
				else
				{
					itemView.gameObject.SetGoActive(bActive: false);
					uIToolTipNotifier.gameObject.SetGoActive(bActive: false);
				}
			}
			_eqPageText.text = _eqPage + "/" + GetMaxEqPage().ToString();
		}

		private List<ItemStruct> GetEqList(EquipmentItemType eqType)
		{
			return SingletonBase<PlayerBackpack>.Instance.BpEqList[eqType];
		}

		private int GetMaxEqPage()
		{
			List<ItemStruct> eqList = GetEqList(_nowEquipmentItemType);
			if (eqList == null)
			{
				return 1;
			}
			int count = eqList.Count;
			int count2 = _unwearEqList.Count;
			return 1 + (count - 1) / count2;
		}

		private void EqPageNext()
		{
			if (_eqPage < GetMaxEqPage())
			{
				_eqPage++;
				ShowUnwearEq();
			}
		}

		private void EqPagePrev()
		{
			if (_eqPage > 1)
			{
				_eqPage--;
				ShowUnwearEq();
			}
		}

		private void AutoUpgrade(GameObject go)
		{
			if (IsUpgrade() && _selectRole != null)
			{
				RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_selectRole.uid);
				_uiEquipmentAutoUpgradeCost.AutoShowUpgrade(role, _nowEquipmentType);
			}
		}

		private void ConfirmRemoveEq(UnitSettingOption[] param)
		{
			if (!_waitRpc)
			{
				_waitRpc = true;
				SingletonBase<PlayerBackpack>.Instance.SendWearEquipment(_nowEquipmentItemType, 0, 0, 0, _selectRole.uid);
			}
		}

		private void CancelRemoveEqCost(UnitSettingOption[] param)
		{
		}

		private void ShowReserveRemoveEqTimes(string roleUid, EquipmentItemType eqItemType, Action<UnitSettingOption[]> cb)
		{
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_selectRole.uid);
			if (role == null)
			{
				return;
			}
			EquipmentItem equipmentItem = role.GetEquipmentItem(eqItemType);
			if (equipmentItem != null)
			{
				if (equipmentItem.EquippedTimes < 0)
				{
					cb(null);
					return;
				}
				int contentID = 2000903;
				List<string> list = new List<string>();
				list.Add(equipmentItem.EquippedTimes.ToString());
				BR.GSceneMgr.ShowConfirmCacelMsg(contentID, cb, CancelRemoveEqCost, UnitSettingOption.TextFormatParam(list.ToArray()));
			}
		}

		private void RemoveEq()
		{
			ShowReserveRemoveEqTimes(_selectRole.uid, _nowEquipmentItemType, ConfirmRemoveEq);
		}

		private void ConfirmCostBcToWearEq(UnitSettingOption[] param)
		{
			int num = (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash);
			if (num >= 50)
			{
				SendWearEquipment();
			}
			else
			{
				CommonUtil.ShowPrepayMsg(null, null);
			}
		}

		private void ConfirmCostItemToWearEq(UnitSettingOption[] param)
		{
			SendWearEquipment();
		}

		private void ShowCostToWearEquipment()
		{
			int num = 100;
			int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(num);
			List<string> list = new List<string>();
			int contentID = 2000901;
			if (itemCount >= 1)
			{
				string itemName = RTDesignUtil.ItemForm.GetRow(num).ItemName;
				list.Add(itemName);
				list.Add(1.ToString());
				BR.GSceneMgr.ShowConfirmCacelMsg(contentID, ConfirmCostItemToWearEq, CancelRemoveEqCost, UnitSettingOption.TextFormatParam(list.ToArray()));
			}
			else
			{
				string currencyTextString = CommonUtil.GetCurrencyTextString(CurrencyType.Cash);
				list.Add(currencyTextString);
				list.Add(50.ToString());
				BR.GSceneMgr.ShowConfirmCacelMsg(contentID, ConfirmCostBcToWearEq, CancelRemoveEqCost, UnitSettingOption.TextFormatParam(list.ToArray()));
			}
		}

		private void SendWearEquipment()
		{
			if (!(_selectItem == null) && !_waitRpc)
			{
				_waitRpc = true;
				SingletonBase<PlayerBackpack>.Instance.SendWearEquipment(_nowEquipmentItemType, _selectItem.ItemStruct.CbpType, _selectItem.ItemStruct.SlotId, _selectItem.ItemStruct.Id, _selectRole.uid);
				_tempItem = null;
			}
		}

		private void ConfirmWearRemoveEq(UnitSettingOption[] param)
		{
			EquipmentItem equipmentItem = new EquipmentItem(_selectItem.ItemStruct);
			if (equipmentItem != null)
			{
				if (equipmentItem.EquippedTimes == 0)
				{
					ShowCostToWearEquipment();
					return;
				}
				if (equipmentItem.EquippedTimes > 0)
				{
					int contentID = 2000902;
					List<string> list = new List<string>();
					list.Add(equipmentItem.EquippedTimes.ToString());
					BR.GSceneMgr.ShowConfirmCacelMsg(contentID, ConfirmCostItemToWearEq, null, UnitSettingOption.TextFormatParam(list.ToArray()));
					return;
				}
			}
			SendWearEquipment();
		}

		private void ShowSwicthEqTimes(int removeTimes, int wearTimes)
		{
			int contentID = 2000904;
			List<string> list = new List<string>();
			list.Add(removeTimes.ToString());
			list.Add(wearTimes.ToString());
			BR.GSceneMgr.ShowConfirmCacelMsg(contentID, ConfirmCostItemToWearEq, null, UnitSettingOption.TextFormatParam(list.ToArray()));
		}

		private int MasterEqGetRoleGroup(EquipmentItem equipmentItem)
		{
			return RTDesignUtil.EquipmentForm.GetRow(equipmentItem.EquipmentId).Master;
		}

		private string RoleGroupGetRoleName(int roleGroup)
		{
			List<int> roleIdListByGroupId = RTDesignUtil.RoleForm.GetRoleIdListByGroupId(roleGroup);
			if (roleIdListByGroupId.Count > 0)
			{
				int iRowId = roleIdListByGroupId[0];
				return RTDesignUtil.RoleForm.GetRow(iRowId).Name;
			}
			return string.Empty;
		}

		private void DoEquip(GameObject o)
		{
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_selectRole.uid);
			if (role != null && !(_tempItem == null))
			{
				_selectItem = _tempItem.GetComponent<ItemView>();
				EquipmentItem equipmentItem = new EquipmentItem(_selectItem.ItemStruct);
				if (!role.IsDedicated(equipmentItem))
				{
					int roleGroup = MasterEqGetRoleGroup(equipmentItem);
					string item = RoleGroupGetRoleName(roleGroup);
					int contentID = 2001127;
					List<string> list = new List<string>();
					list.Add(item);
					BR.GSceneMgr.ShowConfirmMsg(contentID, CancelRemoveEqCost, UnitSettingOption.TextFormatParam(list.ToArray()));
				}
				else if (CheckEquipNoFit(null, equipmentItem.Id))
				{
					BR.GSceneMgr.ShowConfirmCacelMsg(245, WearEq, null);
				}
				else
				{
					WearEq(null);
				}
			}
		}

		private void WearEq(UnitSettingOption[] unitSettingOption)
		{
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_selectRole.uid);
			if (role == null)
			{
				return;
			}
			EquipmentItem equipmentItem = role.GetEquipmentItem(_nowEquipmentItemType);
			if (equipmentItem != null)
			{
				if (equipmentItem.EquippedTimes < 0)
				{
					ConfirmWearRemoveEq(null);
					return;
				}
				EquipmentItem equipmentItem2 = new EquipmentItem(_selectItem.ItemStruct);
				if (equipmentItem2.EquippedTimes > 0)
				{
					ShowSwicthEqTimes(equipmentItem.EquippedTimes, equipmentItem2.EquippedTimes);
				}
				else
				{
					ShowReserveRemoveEqTimes(_selectRole.uid, _nowEquipmentItemType, ConfirmWearRemoveEq);
				}
			}
			else
			{
				ConfirmWearRemoveEq(null);
			}
		}

		private void HoverItem(GameObject o, bool state)
		{
			if (state)
			{
				ItemStruct itemStruct = o.GetComponent<ItemView>().ItemStruct;
				if (itemStruct != null)
				{
					EquipmentItem equipmentItem = new EquipmentItem(itemStruct);
					_uiEquipmentCharifo.SetItem(equipmentItem);
					_afterItem.GetComponent<ItemView>().SetItem(itemStruct, equipmentItem.Lv);
					_afterItem.gameObject.SetGoActive(bActive: true);
					CheckEquipNoFit(_afterEqNotMasterNotify, itemStruct.Id);
					SetEqInfo(_afterEqInfo, itemStruct.Id, equipmentItem);
				}
			}
			else if (_selectRole != null)
			{
				RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_selectRole.uid);
				EquipmentItem equipmentItem2 = role.GetEquipmentItem(_nowEquipmentItemType);
				if (equipmentItem2 != null)
				{
					_uiEquipmentCharifo.SetItem(equipmentItem2);
				}
				else
				{
					_uiEquipmentCharifo.SetItem(0);
				}
				ItemStruct itemStruct = new ItemStruct();
				_afterItem.GetComponent<ItemView>().SetItem(itemStruct);
				_afterItem.gameObject.SetGoActive(bActive: true);
				SetEqInfo(_afterEqInfo, 0);
				CheckEquipNoFit(_afterEqNotMasterNotify, 0);
			}
		}

		private void SelectItem(GameObject o)
		{
			_tempItem = o;
			ItemStruct itemStruct = o.GetComponent<ItemView>().ItemStruct;
			if (itemStruct != null)
			{
				EquipmentItem equipmentItem = new EquipmentItem(itemStruct);
				_uiEquipmentCharifo.SetItem(equipmentItem);
				_afterItem.GetComponent<ItemView>().SetItem(itemStruct, equipmentItem.Lv);
				_afterItem.gameObject.SetActive(value: true);
				CheckEquipNoFit(_afterEqNotMasterNotify, itemStruct.Id);
				SetEqInfo(_afterEqInfo, itemStruct.Id, equipmentItem);
			}
		}
	}
}
