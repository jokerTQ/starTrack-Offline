using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common.Button;
using Game.Design;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Enhance
{
	public class UITechItemGroup : MonoBehaviour
	{
		[SerializeField]
		private UITechItem[] techItems;

		[SerializeField]
		private ConfirmBtn upgradeBtn;

		[SerializeField]
		private UISprite starSprite;

		private bool isHidingUpgradeBtn;

		private int maxTechNum;

		private bool isHiding;

		public void Init()
		{
			maxTechNum = techItems.Length;
			for (int i = 0; i < maxTechNum; i++)
			{
				techItems[i].Init();
			}
			isHidingUpgradeBtn = false;
			upgradeBtn.Init();
		}

		public void SetValue(List<R_DesignCabinTechRow> techRows)
		{
			int count = techRows.Count;
			if (count > maxTechNum)
			{
				Log.Warn("rowCount > maxTechNum");
			}
			for (int i = 0; i < maxTechNum; i++)
			{
				if (i < count)
				{
					techItems[i].SetValue(techRows[i]);
				}
				else
				{
					techItems[i].Hide();
				}
			}
			if (isHiding)
			{
				base.gameObject.SetGoActive(bActive: true);
				isHiding = false;
			}
		}

		public void Hide()
		{
			if (!isHiding)
			{
				base.gameObject.SetGoActive(bActive: false);
				isHiding = true;
			}
		}

		public void SetEnableUnlockTech(bool enableState, UIEnhanceInfo uiEnhanceInfo)
		{
			for (int i = 0; i < maxTechNum; i++)
			{
				techItems[i].SetEnableUnlock(enableState, uiEnhanceInfo);
			}
			if (enableState)
			{
				starSprite.spriteName = "sprite_RatingStar";
			}
			else
			{
				starSprite.spriteName = "sprite_RatingSlot";
			}
		}

		public void SetEnableUpgrade(bool enableState)
		{
			if (enableState)
			{
				upgradeBtn.IsEnable = true;
			}
			else
			{
				upgradeBtn.IsEnable = false;
			}
			if (isHidingUpgradeBtn)
			{
				upgradeBtn.Show();
				isHidingUpgradeBtn = false;
			}
		}

		public void HideUpgradeBtn()
		{
			if (!isHidingUpgradeBtn)
			{
				upgradeBtn.Hide();
				isHidingUpgradeBtn = true;
			}
		}

		public void SetUnlockState(CabinDataInfo cabinDataInfo, UIEnhanceInfo uiEnhanceInfo)
		{
			for (int i = 0; i < maxTechNum; i++)
			{
				if (!techItems[i].IsHiding && techItems[i].TechRow.IsAvailable() && cabinDataInfo.UnLockTechList.ContainsKey(techItems[i].TechRow.Id))
				{
					techItems[i].SetUnLocked(uiEnhanceInfo);
				}
			}
		}

		public void AddOnClickImproveBtnCB(UITechItem.OnClickImproveTechBtnCB callback)
		{
			for (int i = 0; i < maxTechNum; i++)
			{
				techItems[i].AddOnClickImproveBtnCB(callback);
			}
		}

		public void AddOnClickUpgradeBtnCB(Action callback)
		{
			upgradeBtn.AddOnClickBtnCB(callback);
		}

		public R_DesignCabinTechRow GetHoveringItemRowData(GameObject itemObj)
		{
			for (int i = 0; i < maxTechNum; i++)
			{
				if (techItems[i].BtnObj == itemObj)
				{
					return techItems[i].TechRow;
				}
			}
			return default(R_DesignCabinTechRow);
		}
	}
}
