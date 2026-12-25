using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Design;
using Game.Gui.Component.Cabin.Components;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Enhance
{
	public class UIEnhanceInfo : UICabinSubUIBase
	{
		[SerializeField]
		private UITechItemGroup[] itemGroup;

		[SerializeField]
		private UIHidableLabel hoveringItemDataLabel;

		[SerializeField]
		private GameObject _selectTechItemEffect;

		private GameObject curHoveringItemObj;

		private void OnEnable()
		{
			hoveringItemDataLabel.Init();
			_selectTechItemEffect.SetGoActive(bActive: false);
		}

		public void Init()
		{
			InitBase();
			for (int i = 0; i < itemGroup.Length; i++)
			{
				itemGroup[i].Init();
			}
		}

		public override void SetContent(CabinDataInfo cabinDataInfo)
		{
			base.SetContent(cabinDataInfo);
			if (!base.IsShowing)
			{
				return;
			}
			curHoveringItemObj = null;
			R_DesignCabinTechGroupRow row = RTDesignUtil.CabinTechGroupForm.GetRow(cabinDataInfo.Row.ImplementGroup);
			if (!row.IsAvailable())
			{
				Log.Warn("techGroupRow == null");
				return;
			}
			Dictionary<int, List<R_DesignCabinTechRow>> dictionary = new Dictionary<int, List<R_DesignCabinTechRow>>();
			for (int i = 0; i < row.TechLookUp.Count; i++)
			{
				if (row.TechLookUp[i] > 0 && RTDesignUtil.CabinTechForm.HasRow(row.TechLookUp[i]))
				{
					R_DesignCabinTechRow row2 = RTDesignUtil.CabinTechForm.GetRow(row.TechLookUp[i]);
					if (!dictionary.ContainsKey(row2.TechRank))
					{
						dictionary.Add(row2.TechRank, new List<R_DesignCabinTechRow>());
					}
					dictionary[row2.TechRank].Add(row2);
				}
			}
			int num = cabinDataInfo.Row.CabinRank + 1;
			for (int j = 0; j < itemGroup.Length; j++)
			{
				int num2 = j + 1;
				if (dictionary.ContainsKey(num2))
				{
					itemGroup[j].SetValue(dictionary[num2]);
					if (num2 == num)
					{
						itemGroup[j].SetEnableUpgrade(enableState: true);
					}
					else if (num2 < num)
					{
						itemGroup[j].HideUpgradeBtn();
					}
					else
					{
						itemGroup[j].SetEnableUpgrade(enableState: false);
					}
					if (num2 <= num - 1)
					{
						itemGroup[j].SetEnableUnlockTech(enableState: true, this);
						itemGroup[j].SetUnlockState(cabinDataInfo, this);
					}
					else
					{
						itemGroup[j].SetEnableUnlockTech(enableState: false, this);
					}
				}
				else
				{
					itemGroup[j].Hide();
				}
			}
		}

		public void AddOnClickImproveBtnCB(UITechItem.OnClickImproveTechBtnCB callback)
		{
			for (int i = 0; i < itemGroup.Length; i++)
			{
				itemGroup[i].AddOnClickImproveBtnCB(callback);
			}
		}

		public void AddOnClickUpgradeBtnCB(Action callback)
		{
			for (int i = 0; i < itemGroup.Length; i++)
			{
				itemGroup[i].AddOnClickUpgradeBtnCB(callback);
			}
		}

		public void UpdateHoveringItem(GameObject itemObj)
		{
			if (itemObj == null)
			{
				hoveringItemDataLabel.Hide();
			}
			else if (!(curHoveringItemObj == itemObj))
			{
				curHoveringItemObj = itemObj;
				R_DesignCabinTechRow hoveringItemRowData = GetHoveringItemRowData(itemObj);
				if (hoveringItemRowData.IsAvailable())
				{
					string text = $"{RTDesignUtil.TextForm.GetText(hoveringItemRowData.TechNameID)}\n{RTDesignUtil.TextForm.GetText(hoveringItemRowData.TechDescription)}";
					hoveringItemDataLabel.SetText(text);
				}
				else
				{
					hoveringItemDataLabel.Hide();
				}
			}
		}

		public void ShowItemText(GameObject itemObj)
		{
			if (itemObj == null)
			{
				hoveringItemDataLabel.Hide();
				_selectTechItemEffect.SetGoActive(bActive: false);
				return;
			}
			R_DesignCabinTechRow hoveringItemRowData = GetHoveringItemRowData(itemObj);
			if (hoveringItemRowData.IsAvailable())
			{
				string text = $"{RTDesignUtil.TextForm.GetText(hoveringItemRowData.TechNameID)}\n{RTDesignUtil.TextForm.GetText(hoveringItemRowData.TechDescription)}";
				hoveringItemDataLabel.SetText(text);
				_selectTechItemEffect.SetGoActive(bActive: true);
				_selectTechItemEffect.transform.parent = itemObj.transform;
				_selectTechItemEffect.transform.localPosition = Vector3.zero;
			}
			else
			{
				hoveringItemDataLabel.Hide();
				_selectTechItemEffect.SetGoActive(bActive: false);
			}
		}

		private R_DesignCabinTechRow GetHoveringItemRowData(GameObject itemObj)
		{
			R_DesignCabinTechRow r_DesignCabinTechRow = default(R_DesignCabinTechRow);
			for (int i = 0; i < itemGroup.Length; i++)
			{
				r_DesignCabinTechRow = itemGroup[i].GetHoveringItemRowData(itemObj);
				if (r_DesignCabinTechRow.IsAvailable())
				{
					return r_DesignCabinTechRow;
				}
			}
			return default(R_DesignCabinTechRow);
		}
	}
}
