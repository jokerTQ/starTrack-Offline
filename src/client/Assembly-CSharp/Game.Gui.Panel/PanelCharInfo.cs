using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Avatar;
using Game.Gui.Component.Battle.Watch;
using Game.Gui.Component.Common;
using Game.Gui.Component.Orbment.Enigma;
using Game.Gui.Component.Sharing;
using Game.Gui.Panel.Orbment;
using Game.Gui.Panel.StarPlate;
using Game.Player.Orbment;
using Game.Player.Quest;
using Game.Player.Role;
using Game.Player.StarPlate;
using Game.Player.StarStone;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelCharInfo : PanelBase
	{
		[SerializeField]
		[Header("Main UI")]
		private List<UIToggle> _tgTabs;

		[SerializeField]
		private UIButton _btnNext;

		[SerializeField]
		private UIButton _btnPre;

		[SerializeField]
		private UIAvatarMenu _avatarMenu;

		[SerializeField]
		private UIRoleSharingMenu _sharingMenu;

		[SerializeField]
		private UIToggle _tgRoleLock;

		[Header("Sub UI")]
		[SerializeField]
		private RoleInfoAttribute _attribute;

		[SerializeField]
		private UIEnigma _orbment;

		[SerializeField]
		private UnlockRelationMenu _relationMenu;

		[SerializeField]
		private SubPanelStarPlateSocket _subPanelStarPlateSocket;

		[SerializeField]
		private UISlotSkillGroupPanel _slotSkillGroupPanel;

		[SerializeField]
		private GameObject _genericBtn;

		[SerializeField]
		private GameObject _craftBtn;

		[SerializeField]
		private GameObject _enigmaBtn;

		[SerializeField]
		private GameObject _starPlateBtn;

		[SerializeField]
		[Header("Generic UI")]
		private UILabel _lbRoleName;

		[SerializeField]
		private UILabel _lbRoleDesc;

		[SerializeField]
		private UILabel _previewOpenBtnLabel;

		[SerializeField]
		private UILabel _previewCloseBtnLabel;

		[SerializeField]
		private UISprite _spRoleRank;

		[SerializeField]
		private UISprite _spPortraitLarge;

		[SerializeField]
		private UISprite _spPortraitSmall;

		[SerializeField]
		private UISprite _spRoleElement;

		[SerializeField]
		private GameObject _equipmentCard;

		[SerializeField]
		private GameObject _levelCard;

		[SerializeField]
		private GameObject _previewOpenBtn;

		[SerializeField]
		private GameObject _previewCloseBtn;

		[SerializeField]
		private RarityComponent _rarity;

		[SerializeField]
		private RoleInfoAttributePreviewMenu _roleInfoAttributePreviewMenu;

		[Header("Introduction UI")]
		[SerializeField]
		private GameObject _btnIntroduction;

		[SerializeField]
		private GameObject _uiIntroductionObj;

		[SerializeField]
		private UILabel _charName;

		[SerializeField]
		private UILabel _charIntroduction;

		[SerializeField]
		private UIEquipmentCard _uiEquipmentCard;

		[SerializeField]
		[Header("Switch Menu UI")]
		private UIGrid _switchMenuGrid;

		[SerializeField]
		private GameObject _switchMenu;

		[SerializeField]
		private UIButton _trainingBtn;

		[SerializeField]
		private UIButton _advancingBtn;

		[SerializeField]
		private UIButton _formationBtn;

		[SerializeField]
		private UIButton _craftUpBtn;

		[SerializeField]
		private UIButton _equipmentBtn;

		[SerializeField]
		private UIButton _kizunaBtn;

		[SerializeField]
		private UIButton _orbmentBtn;

		[SerializeField]
		private UIButton _trainingBtnFx;

		[SerializeField]
		private UIButton _advancingBtnFx;

		[SerializeField]
		private UIButton _formationBtnFx;

		[SerializeField]
		private UIButton _craftUpBtnFx;

		[SerializeField]
		private UIButton _equipmentBtnFx;

		[SerializeField]
		private UIButton _kizunaBtnFx;

		[SerializeField]
		private UIButton _orbmentBtnFx;

		[SerializeField]
		[Header("PlayTween")]
		private UIPlayTween _ptEnterNormal;

		[SerializeField]
		private UIPlayTween _ptEnterGacha;

		[Header("Legend UI")]
		[SerializeField]
		private GameObject _mainLegend;

		[SerializeField]
		private GameObject _subLegend;

		public GameObject portrait;

		public GameObject bg;

		public GameObject autobiography;

		public GameObject _openSlotSkillGroupPanelBtn;

		private int _nowIndex;

		private RoleData _role;

		private List<RoleData> _roleList;

		private Dictionary<string, bool> _roleLockChanges;

		private DisplayType _dType;

		private InfoType _infoType;

		public RoleData Role
		{
			get
			{
				return _role;
			}
			set
			{
				_role = value;
			}
		}

		public Action OnClosePanel { get; set; }

		public DisplayType DType
		{
			get
			{
				return _dType;
			}
			set
			{
				_dType = value;
				if (_dType == DisplayType.Player)
				{
					_previewOpenBtnLabel.text = CommonUtil.GetText(200009901);
					_previewCloseBtnLabel.text = CommonUtil.GetText(200009902);
				}
				else
				{
					_previewOpenBtnLabel.text = CommonUtil.GetText(200001248);
					_previewCloseBtnLabel.text = CommonUtil.GetText(200001246);
				}
			}
		}

		private UIPlayTween PtEnter
		{
			get
			{
				if (_dType == DisplayType.Gacha)
				{
					return _ptEnterGacha;
				}
				return _ptEnterNormal;
			}
		}

		public InfoType InfoType
		{
			get
			{
				return _infoType;
			}
			set
			{
				_infoType = value;
				UpdateSwitchMenu();
			}
		}

		protected override void OnPanelAwake()
		{
			UIEventListener.Get(_btnNext.gameObject).onClick = OnCharNextClick;
			UIEventListener.Get(_btnPre.gameObject).onClick = OnCharPreClick;
			UIEventListener.Get(_tgRoleLock.gameObject).onClick = EditLockStatus;
			UIEventListener.Get(_btnIntroduction).onClick = OpenUICharIntroduction;
			UIEventListener.Get(_previewOpenBtn.gameObject).onClick = OnOpenPreviewBtnClick;
			UIEventListener.Get(_previewCloseBtn.gameObject).onClick = OnClosePreviewBtnClick;
			UIEventListener.Get(_openSlotSkillGroupPanelBtn).onClick = OnOpenSlotSkillGroupPanelClick;
			UIEventListener.Get(_genericBtn).onClick = OnGenericClick;
			UIEventListener.Get(_craftBtn).onClick = OnCraftClick;
			UIEventListener.Get(_enigmaBtn).onClick = OnEnigmaClick;
			UIEventListener.Get(_starPlateBtn).onClick = OnStarPlateClick;
			EventDelegate.Add(_trainingBtn.onClick, OnTrainingClick);
			EventDelegate.Add(_advancingBtn.onClick, OnAdvancingClick);
			EventDelegate.Add(_formationBtn.onClick, OnFormationClick);
			EventDelegate.Add(_craftUpBtn.onClick, OnCraftUpClick);
			EventDelegate.Add(_equipmentBtn.onClick, OnEquipmentClick);
			EventDelegate.Add(_kizunaBtn.onClick, OnKizunaClick);
			EventDelegate.Add(_orbmentBtn.onClick, OnOrbmentClick);
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			SingletonBase<PlayerStarStone>.Instance.starPlateUIEnable = true;
			SingletonBase<PlayerStarPlate>.Instance.starPlateUIEnable = true;
			InitCommExitBtn();
			UpdateCharInfo();
			CheckStarPlateBtnEnable();
			if (_roleList == null)
			{
				_btnNext.gameObject.SetGoActive(bActive: false);
				_btnPre.gameObject.SetGoActive(bActive: false);
			}
			PtEnter.Play(forward: true);
			_sharingMenu.transform.localPosition = base.transform.localPosition;
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(2, OnRoleDataUpdate);
			BR.GSwipeMgr.RegisterSwipeObject(base.gameObject, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Right, delegate
			{
				OnCharPreClick(null);
			});
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Left, delegate
			{
				OnCharNextClick(null);
			});
			CloseUICharIntroduction();
			ShowSubPanelStarPlateSocketUI();
		}

		protected override void OnPanelDisable()
		{
			ResetSubToggleStatus();
			_roleList = null;
			Role = null;
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(2, OnRoleDataUpdate);
			BR.GSwipeMgr.UnRegisterSwipeObject(base.gameObject);
		}

		protected override void OnPanelDestroy()
		{
		}

		public void ClosePanel()
		{
			_switchMenu.SetGoActive(bActive: false);
			_openSlotSkillGroupPanelBtn.SetActive(value: true);
			OnCloseFinishDo();
		}

		public void SetRoleList(List<RoleData> roleList, int index, DisplayType displayType)
		{
			_roleList = roleList;
			_nowIndex = index;
			DType = displayType;
			_btnNext.gameObject.SetGoActive(bActive: false);
			_btnPre.gameObject.SetGoActive(bActive: false);
			if (_roleList != null)
			{
				_btnNext.gameObject.SetGoActive(_nowIndex + 1 < roleList.Count);
				_btnPre.gameObject.SetGoActive(_nowIndex > 0);
				Role = _roleList[_nowIndex];
				_switchMenu.SetGoActive(displayType == DisplayType.Normal);
			}
		}

		public void SetRole(RoleData role, DisplayType displayType)
		{
			DType = displayType;
			_btnNext.gameObject.SetGoActive(bActive: false);
			_btnPre.gameObject.SetGoActive(bActive: false);
			Role = role;
			_switchMenu.SetGoActive(displayType == DisplayType.Normal);
		}

		public void UpdateRoleList(RoleData oldRoleData, RoleData newRoleData)
		{
			if (_roleList.IndexOf(oldRoleData) != -1)
			{
				int index = _roleList.IndexOf(oldRoleData);
				_roleList[index] = newRoleData;
			}
		}

		public void ReplaceCurrentRole(RoleData newRole)
		{
			if (_roleList != null)
			{
				_roleList[_nowIndex] = newRole;
			}
			Role = newRole;
			UpdateCharInfo();
		}

		public void ClosePreviewMenu()
		{
			if (_attribute != null)
			{
				_attribute.ClosePreviewing();
			}
		}

		public void SetSharingType(RoleSharingType type)
		{
			if (!(_sharingMenu == null))
			{
				_sharingMenu.SharingType = type;
			}
		}

		private void InitCommExitBtn()
		{
			PanelGacha panel = BR.GCorePanelMgr.GetPanel<PanelGacha>();
			if (!(panel != null) || !panel.gameObject.activeInHierarchy || panel.Step != PanelGacha.GachaShowStatus.Gacha)
			{
				BR.GPanelMgr.PushReturnEvent(ClosePanel);
			}
		}

		private void ButtonCancelOnClick(GameObject go)
		{
			ClosePanel();
		}

		private void OnGenericClick(GameObject go)
		{
			InfoType = InfoType.Generic;
		}

		private void OnCraftClick(GameObject go)
		{
			InfoType = InfoType.Craft;
		}

		private void OnEnigmaClick(GameObject go)
		{
			InfoType = InfoType.Enigma;
		}

		private void OnStarPlateClick(GameObject go)
		{
			InfoType = InfoType.StarPlate;
		}

		private void EditLockStatus(GameObject go)
		{
			if (_roleLockChanges == null)
			{
				_roleLockChanges = new Dictionary<string, bool>();
			}
			Role.locked = !Role.locked;
			if (_roleLockChanges.ContainsKey(Role.uid))
			{
				_roleLockChanges[Role.uid] = Role.locked;
			}
			else
			{
				_roleLockChanges.Add(Role.uid, Role.locked);
			}
		}

		private void OnOpenSlotSkillGroupPanelClick(GameObject go)
		{
			_slotSkillGroupPanel.OpenPanel(_role, canChangeSlotSkillGroup: false);
		}

		private void ShowSubPanelStarPlateSocketUI()
		{
			_subPanelStarPlateSocket.ShowData(_role);
		}

		private void OpenUICharIntroduction(GameObject go)
		{
			_uiIntroductionObj.SetGoActive(bActive: true);
			_charName.text = _role.Name;
			_charIntroduction.text = CommonUtil.GetText(Role.Comment);
			BR.GPanelMgr.PushReturnEvent(CloseUICharIntroduction, _uiIntroductionObj);
		}

		private void CloseUICharIntroduction()
		{
			_uiIntroductionObj.SetGoActive(bActive: false);
		}

		private void OnCharNextClick(GameObject go)
		{
			if (_roleList != null && _nowIndex + 1 < _roleList.Count && !_avatarMenu.IsMenuActivated())
			{
				ClosePreviewMenu();
				_nowIndex++;
				_btnNext.gameObject.SetGoActive(_nowIndex + 1 != _roleList.Count);
				_btnPre.gameObject.SetGoActive(bActive: true);
				Role = _roleList[_nowIndex];
				UpdateCharInfo();
				if (_attribute.IsPreviewing)
				{
					_attribute.OpenPreviewing();
				}
			}
		}

		private void OnCharPreClick(GameObject go)
		{
			if (_roleList != null && _nowIndex - 1 >= 0 && !_avatarMenu.IsMenuActivated())
			{
				ClosePreviewMenu();
				_nowIndex--;
				_btnNext.gameObject.SetGoActive(bActive: true);
				_btnPre.gameObject.SetGoActive(_nowIndex - 1 >= 0);
				Role = _roleList[_nowIndex];
				UpdateCharInfo();
				if (_attribute.IsPreviewing)
				{
					_attribute.OpenPreviewing();
				}
			}
		}

		private void OnOpenPreviewBtnClick(GameObject go)
		{
			_previewOpenBtn.SetGoActive(bActive: false);
			_previewCloseBtn.SetGoActive(bActive: true);
			if (_dType == DisplayType.Player)
			{
				_levelCard.SetGoActive(bActive: false);
				_equipmentCard.SetGoActive(bActive: true);
			}
			else
			{
				_roleInfoAttributePreviewMenu.OpenPreviewing();
				_equipmentCard.SetGoActive(bActive: false);
				_levelCard.SetGoActive(bActive: true);
			}
		}

		private void OnClosePreviewBtnClick(GameObject go)
		{
			_roleInfoAttributePreviewMenu.ClosePreviewing();
			_previewCloseBtn.SetGoActive(bActive: false);
			_previewOpenBtn.SetGoActive(bActive: true);
			_equipmentCard.SetGoActive(bActive: false);
			_levelCard.SetGoActive(bActive: false);
		}

		private void OnTrainingClick()
		{
			if (Role.IsOnExpedition(isReal: true))
			{
				BR.GSceneMgr.ShowConfirmMsg(1223, null);
				return;
			}
			CommonUtil.LaunchRole(UIRolePageType.Training, OpenTrainingCB);
			ClosePanel();
		}

		private void OnAdvancingClick()
		{
			if (Role.IsOnExpedition(isReal: true))
			{
				BR.GSceneMgr.ShowConfirmMsg(1223, null);
			}
			else if (QuestUtil.GetStatus(203) == QuestStatus.Completed)
			{
				CommonUtil.LaunchRole(UIRolePageType.Advancing, OpenAdvancingCB);
				ClosePanel();
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(250, null);
			}
		}

		private void OnFormationClick()
		{
			CommonUtil.LaunchRole(UIRolePageType.Formation, OpenFormationCB);
			ClosePanel();
		}

		private void OnCraftUpClick()
		{
			if (Role.IsOnExpedition(isReal: true))
			{
				BR.GSceneMgr.ShowConfirmMsg(1223, null);
				return;
			}
			CommonUtil.LaunchRole(UIRolePageType.Training, OpenCraftUpCB);
			ClosePanel();
		}

		private void OnEquipmentClick()
		{
			if (Role.NonRegular)
			{
				BR.GSceneMgr.ShowConfirmMsg(1208, null);
				return;
			}
			object[] args = new object[1] { Role };
			BR.GCorePanelMgr.LaunchPanel("panel_eqptupgrade", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, args);
			ClosePanel();
		}

		private void OnKizunaClick()
		{
			if (Role.NonRegular)
			{
				BR.GSceneMgr.ShowConfirmMsg(1209, null);
			}
			else if (QuestUtil.GetStatus(104) == QuestStatus.Completed)
			{
				BR.GCorePanelMgr.LaunchPanel("panel_kizuna", PanelAnchor.Center, OpenKizunaCB, PanelControlOption.ActivePanel);
				ClosePanel();
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(250, null);
			}
		}

		private void OnOrbmentClick()
		{
			if (Role.NonRegular)
			{
				BR.GSceneMgr.ShowConfirmMsg(1206, null);
				return;
			}
			BR.GCorePanelMgr.LaunchPanel("panel_orbment", PanelAnchor.Center, OpenOrbmentCB, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, OrbmentHomeMenuType.Compact);
			ClosePanel();
		}

		private void OpenTrainingCB(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			PanelRole component = resObj.GetComponent<PanelRole>();
			component.RolePageType = UIRolePageType.Training;
			component.SetTrainingBase(Role);
		}

		private void OpenAdvancingCB(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			PanelRole component = resObj.GetComponent<PanelRole>();
			component.RolePageType = UIRolePageType.Advancing;
			component.SetAdvancingBase(Role);
		}

		private void OpenFormationCB(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			PanelRole component = resObj.GetComponent<PanelRole>();
			component.RolePageType = UIRolePageType.Formation;
		}

		private void OpenCraftUpCB(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			PanelRole component = resObj.GetComponent<PanelRole>();
			component.RolePageType = UIRolePageType.Training;
			component.SetCraftRule(isFilterCraft: true);
			component.SetTrainingBase(Role);
		}

		private void OpenKizunaCB(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			PanelKizuna component = resObj.GetComponent<PanelKizuna>();
			component.TeamMenuSelectRole(Role);
		}

		private void OpenOrbmentCB(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			PanelOrbment component = resObj.GetComponent<PanelOrbment>();
			BR.GPanelMgr.RemoveReturnEvent(null);
			BR.GPanelMgr.PushReturnEvent(CloseOrbmentCB, component);
			component.OpenSubPanelOrbmentQuartzs(SetSubOrbmentRole);
			component.MainMenuEntranceTweenOut();
		}

		private void SetSubOrbmentRole()
		{
			PanelSubOrbment component = BR.GCorePanelMgr.GetPanel("panel_sub_orbment").GetComponent<PanelSubOrbment>();
			component.SetRole(Role);
			BR.GPanelMgr.RemoveReturnEvent(null);
		}

		public void CloseOrbmentCB()
		{
			BR.GCorePanelMgr.ClosePanel("panel_orbment");
		}

		private void CheckStarPlateBtnEnable()
		{
			bool flag = RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerStarPlate");
			if (SingletonBase<PlayerStarStone>.Instance.starPlateUIEnable && SingletonBase<PlayerStarPlate>.Instance.starPlateUIEnable && flag)
			{
				_starPlateBtn.SetGoActive(bActive: true);
			}
			else
			{
				_starPlateBtn.SetGoActive(bActive: false);
			}
		}

		private void SetSwitchMenu()
		{
			_trainingBtnFx.isEnabled = !Role.IsOnExpedition();
			_advancingBtnFx.isEnabled = !Role.IsOnExpedition() && QuestUtil.GetStatus(203) == QuestStatus.Completed;
			_craftUpBtnFx.isEnabled = !Role.IsOnExpedition();
			_equipmentBtnFx.isEnabled = !Role.NonRegular;
			_kizunaBtnFx.isEnabled = !Role.NonRegular && QuestUtil.GetStatus(104) == QuestStatus.Completed;
			_orbmentBtnFx.isEnabled = !Role.NonRegular;
		}

		private void ResetSubToggleStatus()
		{
			InfoType = InfoType.Generic;
			for (int i = 0; i < _tgTabs.Count; i++)
			{
				_tgTabs[i].Set(state: false);
			}
			_tgTabs[0].Set(state: true);
			_equipmentCard.SetGoActive(bActive: false);
			_levelCard.SetGoActive(bActive: false);
			_previewCloseBtn.SetGoActive(bActive: false);
			_previewOpenBtn.SetGoActive(bActive: true);
		}

		private void UpdateCharInfo()
		{
			if (Role != null)
			{
				bool flag = !string.IsNullOrEmpty(Role.uid);
				AtlasUtil.LoadAtlas(Role.CharAvgHalf, _spPortraitLarge, LoadAtlasOptions.None, CBPortraitLoad);
				AtlasUtil.LoadAtlas(Role.CharAvgHead, _spPortraitSmall, LoadAtlasOptions.None, CBPortraitLoad);
				CommonUtil.SetElementSprite(_spRoleElement, Role.Element);
				CommonUtil.SetRankSprite(_spRoleRank, Role.Rank);
				if (Role.Rank == RoleRank.LE)
				{
					_mainLegend.SetGoActive(bActive: true);
					_subLegend.SetGoActive(bActive: true);
				}
				else
				{
					_mainLegend.SetGoActive(bActive: false);
					_subLegend.SetGoActive(bActive: false);
				}
				if (Role.id <= 100)
				{
					_lbRoleDesc.text = CommonUtil.GetText(Role.Comment);
				}
				else
				{
					_lbRoleDesc.text = string.Empty;
				}
				_lbRoleName.text = Role.Name;
				_attribute.SetRole(Role);
				_rarity.SetRarity(Role);
				_tgRoleLock.gameObject.SetGoActive(flag && _dType != DisplayType.Player);
				_tgRoleLock.value = Role.locked;
				if (_dType == DisplayType.Player)
				{
					_orbment.Orbment = OrbmentUtil.CreateOrbment(Role.OrbmentId, Role.orbment, Role.quartz);
				}
				else if (!flag)
				{
					_orbment.Orbment = OrbmentUtil.CreateOrbment(Role.OrbmentId);
				}
				else if (SingletonBase<PlayerOrbment>.Instance.HasOrbment(Role.uid))
				{
					_orbment.Orbment = SingletonBase<PlayerOrbment>.Instance.GetOrbment(Role.uid);
				}
				else
				{
					Log.Warn("role UID {0} has no orbment", Role.uid);
				}
				_uiEquipmentCard.SetData(_role, visible: true);
				_relationMenu.Role = Role;
				_avatarMenu.SetRole(Role);
				_avatarMenu.gameObject.SetGoActive(_dType != DisplayType.Player && _dType != DisplayType.Conquering);
				_sharingMenu.Role = Role;
				_sharingMenu.gameObject.SetGoActive(flag && _dType != DisplayType.Player && _dType != DisplayType.Conquering);
				SetSwitchMenu();
				InfoType = InfoType.Generic;
				ShowSubPanelStarPlateSocketUI();
			}
		}

		private void CBPortraitLoad(UISprite sprite)
		{
			sprite.MakePixelPerfect();
		}

		private void OnCloseFinishDo()
		{
			if (OnClosePanel != null)
			{
				OnClosePanel();
				OnClosePanel = null;
			}
			if (_roleLockChanges != null && _roleLockChanges.Count > 0)
			{
				SingletonBase<PlayerRole>.Instance.SetLocked(_roleLockChanges);
				_roleLockChanges = null;
			}
			_attribute.ResetCraftSkill();
			BR.GCorePanelMgr.ClosePanel("panel_charinfo");
		}

		private void UpdateSwitchMenu()
		{
			switch (_infoType)
			{
			case InfoType.Generic:
				_advancingBtn.gameObject.SetGoActive(bActive: true);
				_trainingBtn.gameObject.SetGoActive(bActive: true);
				_formationBtn.gameObject.SetGoActive(bActive: true);
				_craftUpBtn.gameObject.SetGoActive(bActive: false);
				_equipmentBtn.gameObject.SetGoActive(bActive: true);
				_kizunaBtn.gameObject.SetGoActive(bActive: true);
				_orbmentBtn.gameObject.SetGoActive(bActive: false);
				_tgTabs[0].Set(state: true);
				break;
			case InfoType.Craft:
				_advancingBtn.gameObject.SetGoActive(bActive: false);
				_trainingBtn.gameObject.SetGoActive(bActive: false);
				_formationBtn.gameObject.SetGoActive(bActive: false);
				_craftUpBtn.gameObject.SetGoActive(bActive: true);
				_equipmentBtn.gameObject.SetGoActive(bActive: true);
				_kizunaBtn.gameObject.SetGoActive(bActive: false);
				_orbmentBtn.gameObject.SetGoActive(bActive: false);
				_tgTabs[1].Set(state: true);
				break;
			case InfoType.Enigma:
				_advancingBtn.gameObject.SetGoActive(bActive: false);
				_trainingBtn.gameObject.SetGoActive(bActive: false);
				_formationBtn.gameObject.SetGoActive(bActive: false);
				_craftUpBtn.gameObject.SetGoActive(bActive: true);
				_equipmentBtn.gameObject.SetGoActive(bActive: true);
				_kizunaBtn.gameObject.SetGoActive(bActive: false);
				_orbmentBtn.gameObject.SetGoActive(bActive: true);
				_tgTabs[2].Set(state: true);
				break;
			case InfoType.StarPlate:
				_advancingBtn.gameObject.SetGoActive(bActive: false);
				_trainingBtn.gameObject.SetGoActive(bActive: false);
				_formationBtn.gameObject.SetGoActive(bActive: false);
				_craftUpBtn.gameObject.SetGoActive(bActive: true);
				_equipmentBtn.gameObject.SetGoActive(bActive: true);
				_kizunaBtn.gameObject.SetGoActive(bActive: false);
				_orbmentBtn.gameObject.SetGoActive(bActive: false);
				_tgTabs[3].Set(state: true);
				break;
			}
			_switchMenuGrid.Reposition();
		}

		private void OnRoleDataUpdate(RoleEvent evt)
		{
			RoleData role = _relationMenu.Role;
			RoleData role2 = SingletonBase<PlayerRole>.Instance.GetRole(role.uid);
			if (role2.uid == Role.uid)
			{
				Role = role2;
			}
			UpdateRoleList(role, role2);
			UpdateCharInfo();
		}
	}
}
