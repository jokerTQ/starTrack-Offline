using System;
using Game.AirshipSimulation;
using Game.Common;
using Game.Common.Button;
using Game.Design;
using Game.Gui.Component.Cabin.Components;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Enhance
{
	public class UIEnhanceImprove : UICabinSubUIBase
	{
		public delegate void OnClickConfirmBtnCB(CabinDataInfo cabinDataInfo, R_DesignCabinTechRow techRow);

		private OnClickConfirmBtnCB onClickConfirmBtnCB;

		[SerializeField]
		private ConfirmBtn improveBtn;

		[SerializeField]
		private UIButton cancelBtn;

		[SerializeField]
		private UISprite techSprite;

		[SerializeField]
		private UILabel techDiscriptLabel;

		[SerializeField]
		private UILabel bonusLabel;

		[SerializeField]
		private UIRequirmentLabel[] requirementLabels;

		private R_DesignCabinTechRow techRow;

		public void Init()
		{
			InitBase();
			improveBtn.Init();
			improveBtn.AddOnClickBtnCB(CbOnClickConfirmBtn);
			for (int i = 0; i < requirementLabels.Length; i++)
			{
				requirementLabels[i].Init();
			}
		}

		public void SetValue(R_DesignCabinTechRow techRow)
		{
			this.techRow = techRow;
			techDiscriptLabel.text = RTDesignUtil.TextForm.GetText(techRow.TechNameID);
			AtlasUtil.LoadAtlas(techRow.TechIcon, techSprite, LoadAtlasOptions.MakePixelPerfect);
			bonusLabel.text = $"[00FF00]{RTDesignUtil.TextForm.GetText(techRow.TechDescription)}[-]";
			R_DesignCostRow row = RTDesignUtil.CostForm.GetRow(techRow.TechPrice);
			improveBtn.IsEnable = UICabinUtil.ProcessCostLabels(requirementLabels, row);
		}

		public void AddOnClickConfirmBtnCB(OnClickConfirmBtnCB callback)
		{
			onClickConfirmBtnCB = (OnClickConfirmBtnCB)Delegate.Combine(onClickConfirmBtnCB, callback);
		}

		public void AddOnClickCancelBtnCB(EventDelegate.Callback callback)
		{
			EventDelegate.Add(cancelBtn.onClick, callback);
		}

		public void TriggerImproveDone()
		{
			BR.GSceneMgr.ShowConfirmMsg(800063, (Action<UnitSettingOption[]>)CbTellPlayerHaveNewRecipe, (UnitSettingOption[])null);
		}

		private void CbOnClickConfirmBtn()
		{
			BR.GSceneMgr.ShowConfirmCacelMsg(800062, TriggerConfirmCB, null);
		}

		private void CbTellPlayerHaveNewRecipe(UnitSettingOption[] args)
		{
			if (techRow.IsAvailable() && techRow.TechRecipe != 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(800094, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void TriggerConfirmCB(UnitSettingOption[] settingOption)
		{
			if (onClickConfirmBtnCB != null)
			{
				onClickConfirmBtnCB(cabinDataInfo, techRow);
			}
		}
	}
}
