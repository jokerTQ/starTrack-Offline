using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.Labels
{
	public class UIQuestStepDescItem : MonoBehaviour
	{
		private const string _ITEM_SPLIT = "-#$#";

		[SerializeField]
		private BoxCollider _boxCollider;

		[SerializeField]
		private UILabel _label;

		private int _tabId;

		private int _itemId;

		public int LabelHeight => (_label != null) ? _label.height : 0;

		public void SetDescText(string text, Color color)
		{
			if (text.Contains("-#$#"))
			{
				string[] array = text.Split(new string[1] { "-#$#" }, StringSplitOptions.None);
				int num = int.Parse(array[1]);
				Dictionary<int, DropInformationData> dropInfoDatas = RTDesignUtil.TrainingEventForm.GetDropInfoDatas();
				using (Dictionary<int, DropInformationData>.Enumerator enumerator = dropInfoDatas.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						DropInformationData value = enumerator.Current.Value;
						Dictionary<int, TrainingIDData> itemInfoList = value.GetItemInfoList();
						if (itemInfoList.ContainsKey(num))
						{
							_tabId = enumerator.Current.Key;
							_itemId = num;
							break;
						}
					}
				}
				if (_tabId != 0)
				{
					_label.text = "[u]" + array[0] + "[/u]";
					UIButton uIButton = base.gameObject.GetComponent<UIButton>();
					if (uIButton == null)
					{
						uIButton = base.gameObject.AddComponent<UIButton>();
					}
					EventDelegate.Add(uIButton.onClick, OnStepClick);
				}
			}
			else
			{
				_label.text = text;
			}
			_label.color = color;
			_boxCollider.size = new Vector3(_label.width, _label.height, 1f);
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
