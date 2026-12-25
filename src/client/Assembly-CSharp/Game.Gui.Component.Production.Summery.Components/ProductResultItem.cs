using Game.Design;
using Game.Player.Currency;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Production.Summery.Components
{
	public class ProductResultItem : MonoBehaviour
	{
		[SerializeField]
		private Transform tweenTransf;

		[SerializeField]
		private UILabel itemNameLabel;

		[SerializeField]
		private UILabel itemCountLabel;

		[SerializeField]
		private UISprite iconSprite;

		private TweenRotation tweenRotation;

		private TweenScale tweenScale;

		private void Awake()
		{
			tweenRotation = tweenTransf.GetComponent<TweenRotation>();
			tweenScale = tweenTransf.GetComponent<TweenScale>();
		}

		public void SetValue(int itemID, int itemCount, int productType)
		{
			if (productType == 2)
			{
				if (!RTDesignUtil.ItemForm.HasRow(itemID))
				{
					Log.Warn("RTDesignUtil.ItemForm.HasRow(itemID) = false. itemID : " + itemID);
					return;
				}
				R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemID);
				AtlasUtil.LoadAtlas(row.Icon, iconSprite, LoadAtlasOptions.MakePixelPerfect, null, 35);
				itemNameLabel.text = row.ItemName;
			}
			else
			{
				itemNameLabel.text = CurrencyUtil.GetCurrencyName((CurrencyType)itemID);
				CurrencyUtil.SetCurrencySprite((CurrencyType)itemID, iconSprite, LoadAtlasOptions.MakePixelPerfect, 35);
			}
			itemCountLabel.text = $"x{itemCount}";
		}

		public void Show()
		{
			tweenRotation.PlayForward();
			tweenScale.PlayForward();
		}

		public void Hide()
		{
			tweenRotation.ResetToBeginning();
			tweenScale.ResetToBeginning();
			tweenTransf.localRotation = Quaternion.Euler(tweenRotation.from);
			tweenTransf.localScale = tweenScale.from;
		}
	}
}
