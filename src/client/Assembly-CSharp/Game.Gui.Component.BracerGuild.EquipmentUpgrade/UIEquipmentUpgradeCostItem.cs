using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel;
using Game.Item;
using Game.Player.Currency;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild.EquipmentUpgrade
{
	public class UIEquipmentUpgradeCostItem : MonoBehaviour
	{
		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private UILabel _name;

		[SerializeField]
		private UILabel _value;

		private Color _colorGreen = new Color(0.2f, 1f, 0.6f, 1f);

		private Color _colorRed = new Color(1f, 0.2f, 0.4f, 1f);

		private int _tabId;

		private int _itemId;

		public void Set(EquipmentUpgradeCostItemData data, bool only = false)
		{
			Set(data.UpgradeCostItemType, data.Id, data.Own, data.Cost, only);
		}

		public void Set(UpgradeCostItemType itemType, int id, int own, int cost, bool only)
		{
			if (id == 0)
			{
				_icon = null;
				_name.text = string.Empty;
				_value.text = string.Empty;
			}
			else if (itemType == UpgradeCostItemType.Currency)
			{
				SetCurrency(id, own, cost, only);
			}
			else
			{
				SetItem(id, own, cost, only);
			}
		}

		private void SetCurrency(int id, int own, int cost, bool only)
		{
			if ((bool)_icon)
			{
				CurrencyUtil.SetCurrencySprite((CurrencyType)id, _icon);
			}
			if ((bool)_name)
			{
				_name.text = CurrencyUtil.GetCurrencyName((CurrencyType)id);
			}
			SetColorValue(own, cost, only);
		}

		private void SetItem(int id, int own, int cost, bool only)
		{
			_tabId = 0;
			_itemId = 0;
			ItemStruct itemStruct = new ItemStruct(id);
			if ((bool)_icon)
			{
				AtlasUtil.LoadAtlas(itemStruct.Icon, _icon);
			}
			if ((bool)_name)
			{
				_name.text = itemStruct.ItemName;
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
				_name.text = "[u]" + _name.text + "[/u]";
				EventDelegate.Add(uIButton.onClick, OnStepClick);
			}
			SetColorValue(own, cost, only);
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

		private void SetColorValue(int own, int cost, bool only)
		{
			if ((bool)_value)
			{
				if (own >= cost)
				{
					_value.color = _colorGreen;
				}
				else
				{
					_value.color = _colorRed;
				}
				if (only)
				{
					_value.text = $"{cost}";
				}
				else
				{
					_value.text = $"{cost}/{own}";
				}
				_value.gameObject.SetGoActive(bActive: true);
			}
		}
	}
}
