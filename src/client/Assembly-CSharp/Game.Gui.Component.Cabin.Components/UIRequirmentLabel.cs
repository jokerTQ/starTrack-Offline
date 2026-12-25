using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Currency;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Components
{
	public class UIRequirmentLabel : UIHidableLabel
	{
		[SerializeField]
		protected UISprite iconSprite;

		private int _tabId;

		private int _itemId;

		public void SetCurrencyIcon(CurrencyType currencyType)
		{
			if (iconSprite != null)
			{
				CurrencyUtil.SetCurrencySprite(currencyType, iconSprite, LoadAtlasOptions.MakePixelPerfect, 25);
			}
		}

		public void SetItemIcon(int spriteRowID)
		{
			if (iconSprite != null)
			{
				AtlasUtil.LoadAtlas(spriteRowID, iconSprite, LoadAtlasOptions.MakePixelPerfect, null, 25);
			}
		}

		public virtual void SetText(string name, int requirNum, long havingNum, int id = -1)
		{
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
					if (itemInfoList.ContainsKey(id))
					{
						_tabId = enumerator.Current.Key;
						_itemId = id;
						break;
					}
				}
			}
			if (_tabId != 0)
			{
				name = "[u]" + name + "[/u]";
				EventDelegate.Add(uIButton.onClick, OnStepClick);
			}
			if (havingNum >= requirNum)
			{
				label.text = $"{name} : [00FF00]{havingNum.ToString()}/{requirNum.ToString()}[-]";
			}
			else
			{
				label.text = $"{name} : [FF0000]{havingNum.ToString()}/{requirNum.ToString()}[-]";
			}
			Show();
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
	}
}
