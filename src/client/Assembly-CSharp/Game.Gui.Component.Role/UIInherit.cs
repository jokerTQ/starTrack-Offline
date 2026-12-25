using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.BracerGuild;
using Game.Gui.Component.Role.Rule;
using Game.Gui.Panel;
using Game.Player.Currency;
using Game.Player.Role;
using Game.Player.Session;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIInherit : MonoBehaviour
	{
		public enum UIInheritStep
		{
			LeftRole = 1,
			RightRole,
			Free
		}

		[HideInInspector]
		public UIRoleMenu uiRoleMenu;

		[SerializeField]
		private UIInheritCharInfo[] _charInfo;

		[SerializeField]
		private UILabel _lbBC;

		[SerializeField]
		private UIPlayTween _ptButtonConfirm;

		[SerializeField]
		private UIButton _btnConfirm;

		[SerializeField]
		private GameObject _btnTutorial;

		[SerializeField]
		private UITrainingFx _trainingFx;

		private InheritRule _rule = new InheritRule();

		private UIInheritStep _step = UIInheritStep.LeftRole;

		private bool _canInherit;

		private long _costBC;

		private RoleData _oldBaseRole;

		private List<int> _oriBaseRoleCraftData;

		private void Awake()
		{
		}

		private void Start()
		{
			_btnConfirm.gameObject.GetOrAddComponent<UIEventListener>().onClick = OnButtonconfirmClick;
			_charInfo[0].SetRoleOnClickAction(OnLeftCharInfoClick);
			_charInfo[1].SetRoleOnClickAction(OnRightCharInfoClick);
		}

		private void OnEnable()
		{
			ResetUI(clean: false);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(35, InheritRoleReceived);
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, EventUpdateCurrencyResult);
			SingletonBase<PlayerSession>.Instance.Event.AddNotExistListener(2, OnSessionLoggedInEvent);
			uiRoleMenu.RoleSlotHandler.AddEventListener(EventType.Press, (UIRoleSlot.BoolDelegate)UIRoleSlotOnPress);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(9, InheritRoleReceived);
				SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, EventUpdateCurrencyResult);
				SingletonBase<PlayerSession>.Instance.Event.RemoveExistListener(2, OnSessionLoggedInEvent);
				uiRoleMenu.RoleSlotHandler.RemoveEventListener(EventType.Press, (UIRoleSlot.BoolDelegate)UIRoleSlotOnPress);
			}
		}

		public void ResetUI(bool clean)
		{
			_step = UIInheritStep.LeftRole;
			_charInfo[0].SetUISelecting(selecting: false);
			_charInfo[1].SetUISelecting(selecting: false);
			if (clean)
			{
				SetLeftChar(null);
				SetRightChar(null);
			}
			else
			{
				_charInfo[0].ResetUI();
				_charInfo[1].ResetUI();
			}
			_rule.SetInheritStep(UIInheritStep.Free);
			uiRoleMenu.RefreshMenu(_rule);
			ResetCurrency();
			CheckCanConfirm(showMsg: false);
		}

		private void ResetCurrency()
		{
			_costBC = 0L;
			_lbBC.text = string.Empty;
			RoleData @char = _charInfo[0].GetChar();
			if (@char == null)
			{
				return;
			}
			R_DesignCostRow row;
			switch (RTDesignUtil.RoleForm.GetRow(@char.id).ReturnType)
			{
			case 0:
				row = RTDesignUtil.CostForm.GetRow(40001);
				break;
			default:
				row = RTDesignUtil.CostForm.GetRow(40002);
				break;
			}
			if (row.IsAvailable())
			{
				_costBC = row.CurrAmount[0];
				_lbBC.text = _costBC + string.Empty;
				if (_costBC > SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash))
				{
					_lbBC.color = Color.red;
				}
				else
				{
					_lbBC.color = Color.white;
				}
			}
		}

		private void ActiveConfirmButton(bool active)
		{
			_ptButtonConfirm.Play(active);
			_btnConfirm.isEnabled = active;
		}

		private void SetLeftChar(RoleData role)
		{
			_charInfo[0].SetCharInfo(role);
			_rule.SetBaseRole(role);
		}

		private void SetRightChar(RoleData role)
		{
			_charInfo[1].SetCharInfo(role);
			_rule.SetSelectRole(role);
		}

		private bool CheckCanSetChar(RoleData role, bool showMsg)
		{
			bool result = false;
			int num = 0;
			switch (InheritRule.CheckCanSet(_charInfo[0].GetChar(), _charInfo[1].GetChar(), role, _step))
			{
			case InheritRule.CheckCanSetType.OK:
				result = true;
				break;
			case InheritRule.CheckCanSetType.NonRegular:
				num = 100020038;
				break;
			case InheritRule.CheckCanSetType.ReturnTypeDiff:
			{
				R_DesignTextRow row = RTDesignUtil.TextForm.GetRow(100020037);
				string strMsg = ((!row.IsAvailable()) ? string.Empty : string.Format(row.Text, _charInfo[0].GetChar().Name));
				BR.GSceneMgr.ShowConfirmMsg(strMsg, null);
				break;
			}
			case InheritRule.CheckCanSetType.IsLegend:
				num = 100020038;
				break;
			}
			if (showMsg && num > 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(num, null);
			}
			return result;
		}

		private bool CheckCanConfirm(bool showMsg)
		{
			bool flag = true;
			int num = 0;
			if (_charInfo[0].GetChar() == null)
			{
				flag = false;
				num = 1;
			}
			else if (_charInfo[1].GetChar() == null)
			{
				flag = false;
				num = 1;
			}
			else if (_costBC > SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash))
			{
				flag = false;
				num = 2;
			}
			if (showMsg && num > 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(num, null);
			}
			ActiveConfirmButton(flag);
			_canInherit = flag;
			return flag;
		}

		private int getCharInheritRarity(RoleData role)
		{
			return RTDesignUtil.RoleForm.GetRow(role.id).ReturnType;
		}

		private void ShowFx(bool success)
		{
			_trainingFx.ForceSuccess(OnFxPlayingFinished);
		}

		private void OnFxPlayingFinished()
		{
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_oldBaseRole.uid);
			BR.GCorePanelMgr.LaunchPanel("panel_craftupgrade", PanelAnchor.Center, OnPanelCraftUpgradeLaunched, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, role);
			ResetUI(clean: true);
		}

		private void OnPanelCraftUpgradeLaunched(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			RoleData newRole = (RoleData)args[0];
			PanelCraftUpgrade panel = BR.GCorePanelMgr.GetPanel<PanelCraftUpgrade>();
			panel.ShowUpgradedCrafts(_oldBaseRole, newRole, null, _oriBaseRoleCraftData);
		}

		private List<int> GetRoleCraftData(RoleData role)
		{
			if (role == null)
			{
				return new List<int>();
			}
			Craft craft = SingletonBase<PlayerRole>.Instance.GetCraft(role.CraftGroup);
			if (craft == null)
			{
				return new List<int>();
			}
			return craft.GetCrafts(role.Rarity, role.AvatarId, role.GetEquipmentItemGroups());
		}

		private void OnButtonconfirmClick(GameObject go)
		{
			if (_canInherit)
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(200011101, InheritConfirm, null, UnitSettingOption.TextFormatParam(_charInfo[0].GetChar().Name, _charInfo[1].GetChar().Name));
			}
		}

		private void InheritConfirm(UnitSettingOption[] settingOption)
		{
			SendInherit();
		}

		private void OnLeftCharInfoClick()
		{
			_step = UIInheritStep.LeftRole;
			_charInfo[0].SetUISelecting(selecting: true);
			_charInfo[1].SetUISelecting(selecting: false);
			_rule.SetInheritStep(_step);
			uiRoleMenu.RefreshMenu(_rule);
		}

		private void OnRightCharInfoClick()
		{
			if (_charInfo[0].GetChar() == null)
			{
				OnLeftCharInfoClick();
				return;
			}
			_step = UIInheritStep.RightRole;
			_charInfo[0].SetUISelecting(selecting: false);
			_charInfo[1].SetUISelecting(selecting: true);
			_rule.SetInheritStep(_step);
			uiRoleMenu.RefreshMenu(_rule);
		}

		private void UIRoleSlotOnPress(UIRoleSlot uiRoleSlot, bool pressed)
		{
			if (pressed)
			{
				return;
			}
			if (uiRoleMenu.LockStatus)
			{
				uiRoleMenu.ChangeRoleLockStatus(uiRoleSlot);
				return;
			}
			bool flag = false;
			RoleData role = uiRoleSlot.UIRole.Role;
			switch (_step)
			{
			case UIInheritStep.LeftRole:
				if (CheckCanSetChar(role, showMsg: true))
				{
					SetLeftChar(role);
					SetRightChar(null);
					ResetCurrency();
					flag = true;
				}
				break;
			case UIInheritStep.RightRole:
				if (CheckCanSetChar(role, showMsg: true))
				{
					SetRightChar(role);
					flag = true;
				}
				break;
			}
			if (flag)
			{
				CheckCanConfirm(showMsg: false);
				uiRoleMenu.RefreshMenu(_rule);
			}
		}

		private void SendInherit()
		{
			RoleData @char = _charInfo[0].GetChar();
			RoleData char2 = _charInfo[1].GetChar();
			if (@char != null && char2 != null)
			{
				if (@char.Rarity < char2.Rarity)
				{
					_oldBaseRole = @char.CloneRole();
				}
				else if (@char.Rarity > char2.Rarity)
				{
					_oldBaseRole = char2.CloneRole();
				}
				else if (@char.level <= char2.level)
				{
					_oldBaseRole = @char.CloneRole();
				}
				else
				{
					_oldBaseRole = char2.CloneRole();
				}
				_oriBaseRoleCraftData = GetRoleCraftData(_oldBaseRole);
				BR.GPanelMgr.RegPureNeedShow("Inherit");
				SingletonBase<PlayerRole>.Instance.PowerUpInherit(@char, char2);
			}
		}

		private void InheritRoleReceived(RoleEvent evt)
		{
			BR.GPanelMgr.UnRegPureNeedShow("Inherit");
			ShowFx(success: true);
		}

		private void EventUpdateCurrencyResult(CurrencyEvent evt)
		{
			ResetCurrency();
			CheckCanConfirm(showMsg: false);
		}

		private void OnSessionLoggedInEvent(SessionEvent e)
		{
			ResetUI(clean: false);
			BR.GPanelMgr.UnRegPureNeedShow("Inherit");
		}
	}
}
