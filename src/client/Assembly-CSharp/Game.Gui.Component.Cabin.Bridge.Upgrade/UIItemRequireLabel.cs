using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Bridge.Upgrade
{
	public class UIItemRequireLabel : MonoBehaviour
	{
		[SerializeField]
		private UILabel itemNameLabel;

		[SerializeField]
		private UILabel numLabel;

		[SerializeField]
		private UISprite iconSprite;

		private bool isHiding;

		private Transform objParent;

		private int _tabId;

		private int _itemId;

		public void Init()
		{
			objParent = base.transform;
			isHiding = false;
		}

		public void SetValue(R_DesignItemRow itemRow, int curNum, int requirNum)
		{
			AtlasUtil.LoadAtlas(itemRow.Icon, iconSprite, LoadAtlasOptions.MakePixelPerfect, null, 30);
			itemNameLabel.text = itemRow.ItemName;
			numLabel.text = $"{curNum.ToString()}/{requirNum.ToString()}";
			if (curNum < requirNum)
			{
				numLabel.color = Color.red;
			}
			else
			{
				numLabel.color = Color.green;
			}
			if (isHiding)
			{
				objParent.localScale = Vector3.one;
				isHiding = false;
			}
			UIButton uIButton = base.gameObject.GetComponent<UIButton>();
			if (uIButton == null)
			{
				uIButton = base.gameObject.AddComponent<UIButton>();
			}
			EventDelegate.Remove(uIButton.onClick, OnStepClick);
			Dictionary<int, DropInformationData> dropInfoDatas = RTDesignUtil.TrainingEventForm.GetDropInfoDatas();
			using (Dictionary<int, DropInformationData>.Enumerator enumerator = dropInfoDatas.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					DropInformationData value = enumerator.Current.Value;
					Dictionary<int, TrainingIDData> itemInfoList = value.GetItemInfoList();
					if (itemInfoList.ContainsKey(itemRow.Id))
					{
						_tabId = enumerator.Current.Key;
						_itemId = itemRow.Id;
						break;
					}
				}
			}
			if (_tabId != 0)
			{
				itemNameLabel.text = "[u]" + itemNameLabel.text + "[/u]";
				EventDelegate.Add(uIButton.onClick, OnStepClick);
			}
		}

		private void OnStepClick()
		{
			SingletonBase<PanelManager>.Instance.LaunchPanel("panel_bracer_journal", PanelAnchor.Center, OnLaunchedPanelJournal, PanelControlOption.ActivePanel);
		}

		private void OnLaunchedPanelJournal(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelJournal panelJournal = resObj as PanelJournal;
			panelJournal.SetTab(2);
			PanelUtil.CheckToLaunchPanel("panel_bracer_journal_combat", PanelAnchor.Center, CombatPanelOpenDropItem, PanelControlOption.ActivePanel, -1);
		}

		private void CombatPanelOpenDropItem()
		{
			PanelJournalCombat panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelJournalCombat>();
			panel.OpenDropItem(_tabId, _itemId);
		}

		public void Hide()
		{
			if (!isHiding)
			{
				objParent.localScale = Vector3.zero;
				isHiding = true;
			}
		}
	}
}
