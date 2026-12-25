using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common.Button;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Cabin.Bridge.SubUI;
using Game.Player.Airship;
using Game.Player.Level;
using Game.Player.Quest;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Bridge.Upgrade
{
	public class UIBridgeUpgradeInfo : UICabinSubUIBase
	{
		[SerializeField]
		private UILabel rankLabel;

		[SerializeField]
		private UILabel levelRequirLable;

		[SerializeField]
		private Transform questLabelParent;

		[SerializeField]
		private UILabel questLabel;

		[SerializeField]
		private UIScrollBar uiScrollBar;

		[SerializeField]
		private UIScrollView uiScrollView;

		[SerializeField]
		private Transform uiTableTransf;

		[SerializeField]
		private UITable uiTable;

		[SerializeField]
		private Transform newCabinLabelTitleTransf;

		[SerializeField]
		private UICabinLabelItem attriLabelSample;

		[SerializeField]
		private UICabinLabelItem newCabinLabelItem;

		[SerializeField]
		private Transform uiBiggerCabinNotifyTransf;

		[SerializeField]
		private ConfirmBtn upgradeBtn;

		private UICabinLabelItemMgr attriLabelMgr;

		private UICabinLabelItemMgr newCabinLabelMgr;

		private Color conditionEnableColor = new Color(0.9843137f, 72f / 85f, 0.47843137f);

		public void Init()
		{
			InitBase();
			upgradeBtn.Init();
			upgradeBtn.AddOnClickBtnCB(Hide);
			attriLabelMgr = new UICabinLabelItemMgr(attriLabelSample, uiTableTransf);
			newCabinLabelTitleTransf.localScale = Vector3.zero;
			newCabinLabelMgr = new UICabinLabelItemMgr(newCabinLabelItem, uiTableTransf);
		}

		public override void Show()
		{
			base.Show();
			SetContent(null);
		}

		public override void SetContent(CabinDataInfo cabinDataInfo)
		{
			if (!base.IsShowing)
			{
				return;
			}
			int shipRank = SingletonBase<PlayerAirship>.Instance.ShipRank;
			int num = shipRank + 1;
			rankLabel.text = num.ToString();
			if (!RTDesignUtil.AirshipUpgradeForm.LookupUpgradeData.ContainsKey(num))
			{
				Log.Warn("designAirshipUpgradeForm.LookupUpgradeData.ContainsKey = false. ID " + num);
				return;
			}
			R_DesignAirshipUpgradeRow newAirshipUpgradeRow = RTDesignUtil.AirshipUpgradeForm.LookupUpgradeData[num];
			R_DesignAirshipUpgradeRow oldAirshipUpgradeRow = default(R_DesignAirshipUpgradeRow);
			if (RTDesignUtil.AirshipUpgradeForm.LookupUpgradeData.ContainsKey(shipRank))
			{
				oldAirshipUpgradeRow = RTDesignUtil.AirshipUpgradeForm.LookupUpgradeData[shipRank];
			}
			bool flag = false;
			if (!RTDesignUtil.UpgradeForm.HasRow(oldAirshipUpgradeRow.UpgradePrice))
			{
				Log.Warn("designUpgradeForm.HasRow = false. ID " + oldAirshipUpgradeRow.UpgradePrice);
				return;
			}
			R_DesignUpgradeRow row = RTDesignUtil.UpgradeForm.GetRow(oldAirshipUpgradeRow.UpgradePrice);
			if (row.Condition1 == 3)
			{
				Level uniqueLevel = SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player);
				flag = uniqueLevel.Lv >= row.Param1;
				levelRequirLable.color = ((!flag) ? Color.red : conditionEnableColor);
				levelRequirLable.text = row.Param1.ToString();
			}
			else
			{
				levelRequirLable.text = "0";
			}
			bool flag2 = true;
			if (row.Condition2 == 2)
			{
				if (!RTDesignUtil.QuestForm.HasRow(row.Param2))
				{
					Log.Warn("designQuestForm.HasRow = false. ID " + row.Param2);
					questLabelParent.localScale = Vector3.zero;
				}
				else
				{
					QuestStatus status = QuestUtil.GetStatus(row.Param2);
					flag2 = status == QuestStatus.Completed;
					questLabel.color = ((!flag2) ? Color.red : conditionEnableColor);
					questLabelParent.localScale = Vector3.one;
					R_DesignQuestRow row2 = RTDesignUtil.QuestForm.GetRow(row.Param2);
					questLabel.text = row2.Name;
				}
			}
			else
			{
				questLabelParent.localScale = Vector3.zero;
			}
			if (oldAirshipUpgradeRow.IsAvailable() && oldAirshipUpgradeRow.ShipModel != newAirshipUpgradeRow.ShipModel)
			{
				uiBiggerCabinNotifyTransf.parent = uiTableTransf;
				uiBiggerCabinNotifyTransf.gameObject.SetGoActive(bActive: true);
			}
			else
			{
				uiBiggerCabinNotifyTransf.gameObject.SetGoActive(bActive: false);
			}
			UICabinUtil.SetAirshipUpgradeAttrLabel(attriLabelMgr, newAirshipUpgradeRow, oldAirshipUpgradeRow);
			List<R_DesignCabinRow> list = new List<R_DesignCabinRow>();
			for (int i = 0; i < RTDesignUtil.CabinForm.RankZeroCabins.Count; i++)
			{
				if (RTDesignUtil.CabinForm.RankZeroCabins[i].BuyShipRankCap == num)
				{
					list.Add(RTDesignUtil.CabinForm.RankZeroCabins[i]);
				}
			}
			newCabinLabelTitleTransf.localScale = Vector3.zero;
			newCabinLabelMgr.ClearAllLabelItems();
			if (list.Count > 0)
			{
				newCabinLabelTitleTransf.parent = uiTableTransf;
				newCabinLabelTitleTransf.localScale = Vector3.one;
				for (int j = 0; j < list.Count; j++)
				{
					UICabinLabelItem newLabelItem = newCabinLabelMgr.GetNewLabelItem();
					newLabelItem.SetLebel(0, list[j].CabinNameString);
				}
			}
			uiScrollBar.value = 0f;
			uiScrollView.ResetPosition();
			Timing.RunCoroutine(RepositionTable());
		}

		private IEnumerator<float> RepositionTable()
		{
			yield return Timing.WaitForOneFrame;
			uiTable.Reposition();
		}

		public void AddOnClickUpgradeBtnCB(Action callback)
		{
			upgradeBtn.AddOnClickBtnCB(callback);
		}
	}
}
