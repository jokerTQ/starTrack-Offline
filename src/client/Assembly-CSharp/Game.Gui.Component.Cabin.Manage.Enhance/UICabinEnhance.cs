using Game.AirshipSimulation;
using Game.Design;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Enhance
{
	public class UICabinEnhance : UICabinTabContent
	{
		[SerializeField]
		private UIEnhanceInfo uiSelect;

		[SerializeField]
		private UIEnhanceUpgrade uiUpgrade;

		[SerializeField]
		private UIEnhanceImprove uiImprove;

		public void Init()
		{
			InitBase();
			uiSelect.Init();
			uiSelect.Hide();
			uiUpgrade.Init();
			uiUpgrade.Hide();
			uiImprove.Init();
			uiImprove.Hide();
			uiSelect.AddOnClickImproveBtnCB(CbOnShowUIImprove);
			uiSelect.AddOnClickUpgradeBtnCB(CbOnShowUIUPgrade);
			uiUpgrade.AddOnClickCancelBtnCB(CbOnShowUISelect);
			uiUpgrade.AddOnUpgradeToTopRankCB(CbOnShowUISelect);
			uiImprove.AddOnClickConfirmBtnCB(CbOnClickImproveConfirmBtnCB);
			uiImprove.AddOnClickCancelBtnCB(CbOnShowUISelect);
		}

		public override void Show()
		{
			base.Show();
			if (!uiSelect.IsShowing && !uiUpgrade.IsShowing && !uiImprove.IsShowing)
			{
				uiSelect.Show();
				uiUpgrade.Hide();
				uiImprove.Hide();
			}
		}

		public override bool Hide()
		{
			if (uiUpgrade.IsShowing)
			{
				uiUpgrade.Hide();
				uiSelect.Show();
				return false;
			}
			if (uiImprove.IsShowing)
			{
				uiImprove.Hide();
				uiSelect.Show();
				return false;
			}
			base.Hide();
			uiSelect.Hide();
			return true;
		}

		public override void SetContent(CabinDataInfo cabinDataInfo)
		{
			uiSelect.SetContent(cabinDataInfo);
			uiImprove.SetContent(cabinDataInfo);
			uiUpgrade.SetContent(cabinDataInfo);
		}

		public override void Refresh()
		{
			uiSelect.Show();
			uiUpgrade.Hide();
			uiImprove.Hide();
		}

		public void HideAllSubUI()
		{
			uiSelect.Hide();
			uiUpgrade.Hide();
			uiImprove.Hide();
		}

		public void UpdateHoveringItem(GameObject hoveringObj)
		{
			uiSelect.UpdateHoveringItem(hoveringObj);
		}

		public void AddOnClickImproveConfirmBtnCB(UIEnhanceImprove.OnClickConfirmBtnCB callback)
		{
			uiImprove.AddOnClickConfirmBtnCB(callback);
		}

		public void AddOnClickUpgradeConfirmBtnCB(UIEnhanceUpgrade.OnClickConfirmBtnCB callback)
		{
			uiUpgrade.AddOnClickConfirmBtnCB(callback);
		}

		public void AddUpgradeCabinSuccessCB(UIEnhanceUpgrade.OnUpgradeSuccessCB callback)
		{
			uiUpgrade.AddUpgradeSuccessCB(callback);
		}

		public void RemoveUpgradeCabinSuccessCB(UIEnhanceUpgrade.OnUpgradeSuccessCB callback)
		{
			uiUpgrade.RemoveUpgradeSuccessCB(callback);
		}

		public void TriggerUpgradeDone()
		{
			uiUpgrade.TriggerUpgradeDone();
		}

		public void TriggerImproveDone()
		{
			uiImprove.TriggerImproveDone();
		}

		private void CbOnShowUIUPgrade()
		{
			uiUpgrade.Show();
			uiSelect.Hide();
			uiImprove.Hide();
		}

		private void CbOnShowUIImprove(R_DesignCabinTechRow techRow)
		{
			uiImprove.SetValue(techRow);
			uiImprove.Show();
			uiUpgrade.Hide();
			uiSelect.Hide();
		}

		private void CbOnShowUISelect()
		{
			uiSelect.Show();
			uiUpgrade.Hide();
			uiImprove.Hide();
		}

		private void CbOnClickImproveConfirmBtnCB(CabinDataInfo cabinDataInfo, R_DesignCabinTechRow techRow)
		{
			CbOnShowUISelect();
		}
	}
}
