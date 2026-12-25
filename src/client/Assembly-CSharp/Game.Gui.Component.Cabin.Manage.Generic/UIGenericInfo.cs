using System;
using Game.AirshipSimulation;
using Game.Common;
using Game.Common.Button;
using Game.Design;
using Game.Gui.Component.Cabin.Components;
using Game.Player.Currency;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Generic
{
	public class UIGenericInfo : UICabinSubUIBase
	{
		private enum ContentMode
		{
			FullContent,
			SimpleContentFromData,
			SimpleContentFromInfo
		}

		public delegate void SellCabin(CabinDataInfo cabinDataInfo);

		public delegate void OnShow();

		private SellCabin onSellCabinCB;

		private OnShow onShowCB;

		[SerializeField]
		private UILabel cabinNameLabel;

		[SerializeField]
		private UISprite[] rankSprites;

		[SerializeField]
		private UIMemberSlotCtrl memberSlotCtrl;

		[SerializeField]
		private UILabel discriptionLabel;

		[SerializeField]
		private BonusHandler bonusHandler;

		[SerializeField]
		private ConfirmBtn sellCabinBtn;

		private R_DesignCabinRow curCabinRow;

		private ContentMode contentMode;

		public UIMemberSlotCtrl MemberSlotCtrl => memberSlotCtrl;

		public void Init()
		{
			InitBase();
			bonusHandler.Init();
			sellCabinBtn.Init();
			sellCabinBtn.AddOnClickBtnCB(OnClickSellCabinBtn);
			SetSellCabinBtnEnable(enable: false);
			memberSlotCtrl.Init();
			memberSlotCtrl.AddSetSlotContentCB(CbRefrshContentWhenMemberChanged);
		}

		public override void Show()
		{
			uiWidget.alpha = 1f;
			if (contentMode == ContentMode.FullContent)
			{
				SetContent(cabinDataInfo);
			}
			else if (contentMode == ContentMode.SimpleContentFromData)
			{
				SetSimpleContent(curCabinRow);
			}
			else if (contentMode == ContentMode.SimpleContentFromInfo)
			{
				SetSimpleContent(cabinDataInfo);
			}
			if (onShowCB != null)
			{
				onShowCB();
			}
		}

		public override void SetContent(CabinDataInfo cabinDataInfo)
		{
			base.SetContent(cabinDataInfo);
			contentMode = ContentMode.FullContent;
			if (base.IsShowing)
			{
				curCabinRow = cabinDataInfo.Row;
				StoreOriCrewListInCabin();
				memberSlotCtrl.SetMaxSlotNum(curCabinRow.PeopleLimit);
				memberSlotCtrl.SetContent(cabinDataInfo);
				SetCabinName(curCabinRow);
				SetRank(curCabinRow);
				SetDiscription(curCabinRow);
				SetBonus(default(R_DesignCabinRow), cabinDataInfo);
				SetSellCabinBtnEnable(enable: false);
			}
		}

		public void SetSimpleContent(R_DesignCabinRow cabinData)
		{
			curCabinRow = cabinData;
			contentMode = ContentMode.SimpleContentFromData;
			if (base.IsShowing)
			{
				SetCabinName(cabinData);
				SetRank(default(R_DesignCabinRow));
				SetDiscription(cabinData);
				SetBonus(cabinData, null);
				memberSlotCtrl.Hide();
				SetSellCabinBtnEnable(enable: false);
			}
		}

		public void SetSimpleContent(CabinDataInfo cabinDataInfo)
		{
			base.cabinDataInfo = cabinDataInfo;
			contentMode = ContentMode.SimpleContentFromInfo;
			if (base.IsShowing)
			{
				curCabinRow = cabinDataInfo.Row;
				SetCabinName(curCabinRow);
				SetRank(curCabinRow);
				SetDiscription(curCabinRow);
				SetBonus(default(R_DesignCabinRow), cabinDataInfo);
				memberSlotCtrl.Hide();
				SetSellCabinBtnEnable(enable: true);
			}
		}

		public void TriggerSellCabinDone()
		{
			BR.GSceneMgr.ShowConfirmMsg(800017, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}

		public void AddOnShowCB(OnShow callback)
		{
			onShowCB = (OnShow)Delegate.Combine(onShowCB, callback);
		}

		public void AddOnClickMemberSlotCB(UIMemberSlot.OnClickSlotCB callback)
		{
			memberSlotCtrl.AddOnClickSlotCB(callback);
		}

		public void AddOnDoubleClickMemberSlotCB(Action callback)
		{
			memberSlotCtrl.AddOnDoubleClickSlotCB(callback);
		}

		public void AddOnDragMemberSlotCB(Action callback)
		{
			memberSlotCtrl.AddOnDragCB(callback);
		}

		public void AddConfirmSellCabinCB(SellCabin callback)
		{
			onSellCabinCB = (SellCabin)Delegate.Combine(onSellCabinCB, callback);
		}

		public void RemoveConfirmSellCabinCB(SellCabin callback)
		{
			onSellCabinCB = (SellCabin)Delegate.Remove(onSellCabinCB, callback);
		}

		private void CbRefrshContentWhenMemberChanged(UIMemberSlot uiMemberSlot)
		{
			cabinDataInfo.CrewList.Clear();
			if (memberSlotCtrl.GetMembersCount() > 0)
			{
				SetCrewListInCabin(memberSlotCtrl.GetMemberUIDsInSlot());
			}
			if (contentMode == ContentMode.FullContent)
			{
				SetBonus(default(R_DesignCabinRow), cabinDataInfo);
			}
			else if (contentMode == ContentMode.SimpleContentFromData)
			{
				SetBonus(curCabinRow, null);
			}
			else if (contentMode == ContentMode.SimpleContentFromInfo)
			{
				SetBonus(default(R_DesignCabinRow), cabinDataInfo);
			}
			SetCrewListInCabin(oriCrewList);
		}

		private void OnClickSellCabinBtn()
		{
			R_DesignCostRow r_DesignCostRow = default(R_DesignCostRow);
			R_DesignCabinRow row = cabinDataInfo.Row;
			if (RTDesignUtil.CostForm.HasRow(row.SalePrice))
			{
				r_DesignCostRow = RTDesignUtil.CostForm.GetRow(row.SalePrice);
				string text = $" {CurrencyUtil.GetCurrencyName(CurrencyType.Mira)} : {r_DesignCostRow.CurrAmount[0].ToString()}";
				BR.GSceneMgr.ShowConfirmCacelMsg(800016, CbConfirmSellCabin, null, UnitSettingOption.TextFormatParam(text));
			}
			else
			{
				Log.Warn("designCostForm.HasRow = false. ID " + row.SalePrice);
			}
		}

		private void CbConfirmSellCabin(UnitSettingOption[] obj)
		{
			if (onSellCabinCB != null)
			{
				onSellCabinCB(cabinDataInfo);
			}
		}

		private void SetSellCabinBtnEnable(bool enable)
		{
			if (enable)
			{
				sellCabinBtn.Show();
			}
			else
			{
				sellCabinBtn.Hide();
			}
		}

		private void SetCabinName(R_DesignCabinRow cabinRow)
		{
			if (cabinRow.IsAvailable())
			{
				cabinNameLabel.text = cabinRow.CabinNameString;
			}
			else
			{
				Log.Warn("cabinRow = null");
			}
		}

		private void SetRank(R_DesignCabinRow row)
		{
			UICabinUtil.SetCabinRank(RTDesignUtil.CabinForm, row, rankSprites);
		}

		private void SetDiscription(R_DesignCabinRow row)
		{
			if (!row.IsAvailable())
			{
				Log.Warn("row == null");
			}
			else
			{
				discriptionLabel.text = row.CabinRefString;
			}
		}

		private void SetBonus(R_DesignCabinRow cabinRow, CabinDataInfo cabinDataInfo)
		{
			bonusHandler.SetContent(cabinRow, cabinDataInfo);
		}
	}
}
