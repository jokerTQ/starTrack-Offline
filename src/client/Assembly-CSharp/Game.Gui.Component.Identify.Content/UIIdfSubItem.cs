using Game.Design;
using Game.Item;
using Game.Player.Currency;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Identify.Content
{
	public class UIIdfSubItem : MonoBehaviour
	{
		private const int ROLE_ICON = 96;

		[SerializeField]
		private UIWidget uiWidget;

		[SerializeField]
		private UITweener[] showTweeners;

		[SerializeField]
		private UITweener[] hideTweeners;

		[SerializeField]
		private UISprite iconSprite;

		[SerializeField]
		private UILabel nameLabel;

		[SerializeField]
		private UILabel countLabel;

		private float[] showTweenDelayTimeArray;

		private float[] hideTweenDelayTimeArray;

		[SerializeField]
		private GameObject hoverUIObj;

		private ItemStruct itemStruct;

		public GameObject HoverUIObj => hoverUIObj;

		public ItemStruct CurItemStruct => itemStruct;

		private void Awake()
		{
			showTweenDelayTimeArray = new float[showTweeners.Length];
			for (int i = 0; i < showTweenDelayTimeArray.Length; i++)
			{
				showTweenDelayTimeArray[i] = showTweeners[i].delay;
			}
			hideTweenDelayTimeArray = new float[hideTweeners.Length];
			for (int j = 0; j < hideTweenDelayTimeArray.Length; j++)
			{
				hideTweenDelayTimeArray[j] = hideTweeners[j].delay;
			}
		}

		private void OnDestroy()
		{
			showTweenDelayTimeArray = null;
			hideTweenDelayTimeArray = null;
			itemStruct = null;
		}

		public void SetContent(ItemStruct itemStruct)
		{
			if (!RTDesignUtil.ItemForm.HasRow(itemStruct.Id))
			{
				Log.Warn("RTDesignUtil.ItemForm.HasRow = false. id : " + itemStruct.Id);
				return;
			}
			this.itemStruct = itemStruct;
			if (itemStruct.Icon != 0)
			{
				AtlasUtil.LoadAtlas(itemStruct.Icon, iconSprite);
			}
			nameLabel.text = itemStruct.ItemName;
			countLabel.text = $"X{itemStruct.Amount}";
		}

		public void SetContent(CurrencyType ct, int amount)
		{
			CurrencyUtil.SetCurrencySprite(ct, iconSprite);
			string currencyName = CurrencyUtil.GetCurrencyName(ct);
			itemStruct = null;
			nameLabel.text = currencyName;
			countLabel.text = $"X{amount}";
		}

		public void SetContent(int roleId, int amount)
		{
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(roleId);
			AtlasUtil.LoadAtlas(96, iconSprite);
			itemStruct = null;
			nameLabel.text = row.Name;
			countLabel.text = $"X{amount}";
		}

		public void Show(bool ignoreDelayTime)
		{
			for (int i = 0; i < showTweeners.Length; i++)
			{
				showTweeners[i].delay = ((!ignoreDelayTime) ? showTweenDelayTimeArray[i] : 0f);
				showTweeners[i].PlayForward();
			}
			for (int j = 0; j < hideTweeners.Length; j++)
			{
				hideTweeners[j].ResetToBeginning();
			}
		}

		public void Hide(bool ignoreDelayTime)
		{
			for (int i = 0; i < showTweeners.Length; i++)
			{
				showTweeners[i].ResetToBeginning();
			}
			for (int j = 0; j < hideTweeners.Length; j++)
			{
				hideTweeners[j].delay = ((!ignoreDelayTime) ? hideTweenDelayTimeArray[j] : 0f);
				hideTweeners[j].PlayForward();
			}
		}
	}
}
