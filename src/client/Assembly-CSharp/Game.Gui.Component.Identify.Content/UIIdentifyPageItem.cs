using Game.Gui.Component.Common;
using Game.Item;
using Game.Player.Currency;
using UnityEngine;

namespace Game.Gui.Component.Identify.Content
{
	public class UIIdentifyPageItem : UIPageItemBase
	{
		[SerializeField]
		private UIIdfSubItem unIdfItem;

		[SerializeField]
		private UIIdfSubItem idfItem;

		[SerializeField]
		private GameObject idfFxObj;

		private UITweener[] idfFxTweeners;

		private bool needShowIdentifyFX;

		public bool NeedShowIdentifyFx
		{
			get
			{
				return needShowIdentifyFX;
			}
			set
			{
				needShowIdentifyFX = value;
			}
		}

		public GameObject UnIdfHoverUIObj => unIdfItem.HoverUIObj;

		public GameObject IdfHoverUIObj => idfItem.HoverUIObj;

		public ItemStruct UnIdfItemStruct => unIdfItem.CurItemStruct;

		public ItemStruct IdfItemStruct => idfItem.CurItemStruct;

		private void Awake()
		{
			idfFxTweeners = idfFxObj.GetComponentsInChildren<UITweener>();
		}

		public void SetUnIdentifyContent(ItemStruct itemStruct)
		{
			unIdfItem.SetContent(itemStruct);
		}

		public void SetIdentifyItem(ItemStruct itemStruct)
		{
			idfItem.SetContent(itemStruct);
			ShowIdentifyItem();
		}

		public void SetIdentifyCurrency(int currencyType, int amount)
		{
			idfItem.SetContent((CurrencyType)currencyType, amount);
			ShowIdentifyItem();
		}

		public void SetIdentifyRole(int roleId, int amount)
		{
			idfItem.SetContent(roleId, amount);
			ShowIdentifyItem();
		}

		public void ShowUnidentifyItem()
		{
			idfItem.Hide(ignoreDelayTime: true);
			unIdfItem.Show(ignoreDelayTime: false);
		}

		private void ShowIdentifyItem()
		{
			unIdfItem.Hide(ignoreDelayTime: true);
			idfItem.Show(!needShowIdentifyFX);
			if (needShowIdentifyFX)
			{
				needShowIdentifyFX = false;
				for (int i = 0; i < idfFxTweeners.Length; i++)
				{
					idfFxTweeners[i].ResetToBeginning();
					idfFxTweeners[i].PlayForward();
				}
			}
		}
	}
}
