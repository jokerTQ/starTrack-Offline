using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel;
using UnityEngine;

namespace Game.Item
{
	public class ItemViewGuide : MonoBehaviour
	{
		private int _tabId;

		private int _itemId;

		public void setButton(int id, UILabel name)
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
				name.text = "[u]" + name.text + "[/u]";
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
	}
}
