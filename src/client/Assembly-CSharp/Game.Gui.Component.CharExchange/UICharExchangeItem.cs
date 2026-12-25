using System;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.PanelFormation;
using Game.Gui.Panel;
using Game.Player.Role;
using Game.Player.RoleShop;
using UnityEngine;

namespace Game.Gui.Component.CharExchange
{
	public class UICharExchangeItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UILabel mAmount;

		[SerializeField]
		private UILabel mTicket;

		[SerializeField]
		private UIButton btnExchange;

		[SerializeField]
		private GameObject mTipCommon;

		[SerializeField]
		private FormationRoleIcon mRoleIfo;

		private int _soulAmount;

		private int _eachNeedSoul;

		private int _ticketAmount;

		private uint UID;

		private RoleData roleData;

		private RoleShopData roleShopData;

		private PanelCharExchange _panelCharExchange;

		public RoleData DummyRole => roleData;

		public void SetInfo(int rid, int num, int max, int tAmount, RoleData role, RoleShopData roleshop, PanelCharExchange panelCharExchange)
		{
			_panelCharExchange = panelCharExchange;
			if (role == null)
			{
				mName.text = "UNKNOW";
				return;
			}
			UID = (uint)rid;
			_soulAmount = num;
			_eachNeedSoul = max;
			_ticketAmount = tAmount;
			roleData = role;
			roleShopData = roleshop;
			mName.text = role.Name;
			mAmount.text = $"{num}/{max}";
			mTicket.text = ((roleshop.DesriptID != 0) ? CommonUtil.GetText(roleshop.DesriptID) : string.Empty);
			mRoleIfo.SetRole(role);
			int num2 = _soulAmount + _ticketAmount;
			btnExchange.isEnabled = num2 >= _eachNeedSoul;
		}

		private int GetCharExChangeCount()
		{
			return _panelCharExchange.GetUICharExChange().GetCharExChangeCount();
		}

		private void onClick_Exchange()
		{
			int inviteMax = (_soulAmount + _ticketAmount) / _eachNeedSoul;
			_panelCharExchange.GetUICharExChange().Open(Exchange, inviteMax);
		}

		private void Exchange()
		{
			R_DesignRoleShopForm roleShopForm = RTDesignUtil.RoleShopForm;
			if (roleShopForm == null)
			{
				return;
			}
			R_DesignItemForm itemForm = RTDesignUtil.ItemForm;
			if (itemForm == null)
			{
				return;
			}
			R_DesignItemRow row = itemForm.GetRow(roleShopData.ItemID);
			if (!row.IsAvailable())
			{
				return;
			}
			R_DesignItemRow row2 = itemForm.GetRow(1000);
			if (!row2.IsAvailable())
			{
				return;
			}
			int count = SingletonBase<PlayerRole>.Instance.RolePool.Count;
			int maxNumber = SingletonBase<PlayerRole>.Instance.MaxNumber;
			if (count + GetCharExChangeCount() > maxNumber)
			{
				BR.GSceneMgr.ShowConfirmMsg(7211, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			num = _eachNeedSoul * GetCharExChangeCount();
			if (GetCharExChangeCount() != 0 && _soulAmount + _ticketAmount >= num)
			{
				if (_soulAmount < num)
				{
					num3 = num - _soulAmount;
					num2 = _soulAmount;
				}
				else
				{
					num2 = num;
				}
				int contentID = 2000103;
				UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(string.Empty);
				if (num2 > 0 && num3 > 0)
				{
					contentID = 2000101;
					unitSettingOption = UnitSettingOption.TextFormatParam(mName.text, row.ItemName, num2.ToString(), row2.ItemName, num3.ToString());
				}
				else if (num2 > 0)
				{
					contentID = 2000103;
					unitSettingOption = UnitSettingOption.TextFormatParam(mName.text, row.ItemName, num2.ToString());
				}
				else if (num3 > 0)
				{
					contentID = 2000103;
					unitSettingOption = UnitSettingOption.TextFormatParam(mName.text, row2.ItemName, num3.ToString());
				}
				BR.GSceneMgr.ShowConfirmCacelMsg(contentID, onClick_Exchange_OK, null, unitSettingOption);
			}
		}

		private void onClick_Exchange_OK(UnitSettingOption[] option)
		{
			SingletonBase<PlayerRoleShop>.Instance.RequestServerExchange(UID, GetCharExChangeCount());
		}

		private void onClick_CharInfo(GameObject go)
		{
			PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, OnClickCharInfoLaunchedPanelCharInfoDo);
		}

		private void OnClickCharInfoLaunchedPanelCharInfoDo()
		{
			PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
			panel.SetRole(roleData, DisplayType.Gacha);
			panel.OnClosePanel = onClick_CloseInfo;
			panel.transform.localPosition = new Vector3(0f, 5f, 0f);
			panel.transform.localScale = Vector3.one;
		}

		private void onClick_CloseInfo()
		{
			PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
			if (panel != null)
			{
				panel.transform.localPosition = Vector3.zero;
				panel.transform.localScale = Vector3.one;
			}
		}

		private void Awake()
		{
			UIEventListener.Get(base.gameObject).onClick = onClick_CharInfo;
			EventDelegate.Add(btnExchange.onClick, onClick_Exchange);
		}
	}
}
