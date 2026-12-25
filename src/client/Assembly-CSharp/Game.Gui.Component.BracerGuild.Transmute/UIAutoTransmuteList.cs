using System.Collections.Generic;
using Game.Gui.UIBasse;
using Game.Item;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild.Transmute
{
	public class UIAutoTransmuteList : UIAutoCreateListBase
	{
		private const int NOT_ENOUGH_SHOW_COUNT = 1;

		[SerializeField]
		private GameObject _confirmBtn;

		[SerializeField]
		private GameObject _cancelBtn;

		[SerializeField]
		private UILabel _expResultText;

		[SerializeField]
		private UITransmuteCost _uiTransmuteCost;

		private UITransmute _uiTransmute;

		public List<ItemStruct> consumeItemList;

		private void Awake()
		{
			UIEventListener.Get(_confirmBtn).onClick = OnConfirmBtnClick;
			UIEventListener.Get(_cancelBtn).onClick = Close;
		}

		public void OpenPanel(UITransmute uiTransmute)
		{
			_uiTransmute = uiTransmute;
			consumeItemList = _uiTransmute.GetConsumeEqList();
			base.gameObject.SetActive(value: true);
			_confirmBtn.SetGoActive(bActive: true);
			for (int i = 0; i < consumeItemList.Count; i++)
			{
				if (_uiTransmute.IsLvMax)
				{
					break;
				}
				_uiTransmute.AddComsumeItem(consumeItemList[i]);
				if (!_uiTransmute.GetUITransmuteInfo().IsResourceEnough())
				{
					if (_uiTransmute.GetComsumeItemCount() == 1)
					{
						_confirmBtn.SetGoActive(bActive: false);
						break;
					}
					RemoveComsumeItem(consumeItemList[i]);
					_confirmBtn.SetGoActive(bActive: true);
					break;
				}
			}
			UpdateUI();
		}

		public new virtual void Close(GameObject go)
		{
			base.gameObject.SetGoActive(bActive: false);
			if (_uiTransmute != null)
			{
				_uiTransmute.ClearComsumeItem();
			}
		}

		public void RemoveComsumeItem(ItemStruct item)
		{
			_uiTransmute.RemoveComsumeItem(item);
			UpdateUI();
		}

		private void OnConfirmBtnClick(GameObject go)
		{
			_uiTransmute.ClickTransmute();
			Close(null);
		}

		private void UpdateUI()
		{
			consumeItemList = _uiTransmute.ConsumeItemDataList;
			_uiTransmuteCost.Reset();
			int provideExp = GetProvideExp(_uiTransmute.ConsumeItemDataList);
			int num = provideExp;
			EnhancedItem newEnhancedItem = null;
			EnhancedItem enhancedItem = new EquipmentItem(_uiTransmute.SelectedEq);
			List<XpUpLookUp> list = enhancedItem.TestExpUp(provideExp, out newEnhancedItem);
			List<int> list2 = new List<int>();
			List<float> list3 = new List<float>();
			float num2 = 0f;
			for (int i = 0; i < list.Count; i++)
			{
				list2.Add(list[i].upgradeId);
				list3.Add(list[i].xpUpRate);
				num2 += list[i].xpUpRate;
			}
			if (list2.Count == 0)
			{
				_uiTransmuteCost.HideCostInfo();
			}
			else
			{
				_uiTransmuteCost.SetCostInfo(list2, list3);
			}
			ItemStruct itemStruct = ((newEnhancedItem.NextItemId == 0) ? newEnhancedItem.GetItem() : new ItemStruct(newEnhancedItem.NextItemId));
			string arg = itemStruct.ItemName;
			EnhancedItem enhancedItem2 = new EnhancedItem(itemStruct);
			if (enhancedItem2.Lv > 0)
			{
				arg = $"{arg}+{enhancedItem2.Lv}";
			}
			_expResultText.text = string.Format("{0}(+{1})", arg, num2.ToString("0.##%"));
			ShowData(consumeItemList.Count);
		}

		private int GetProvideExp(List<ItemStruct> items)
		{
			if (items == null)
			{
				return 0;
			}
			if (items.Count == 0)
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < items.Count; i++)
			{
				EquipmentItem equipmentItem = new EquipmentItem(items[i]);
				num += equipmentItem.ProvidedExp;
			}
			return num;
		}
	}
}
