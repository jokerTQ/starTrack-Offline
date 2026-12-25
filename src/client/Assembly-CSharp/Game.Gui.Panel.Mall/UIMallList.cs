using System.Collections.Generic;
using Defines;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.UIBasse;
using Game.Mall;
using Game.Player.Mall;
using UnityEngine;

namespace Game.Gui.Panel.Mall
{
	public class UIMallList : UICustomListBase
	{
		[SerializeField]
		[Header("Mall")]
		private PanelMall _panelMall;

		[SerializeField]
		private UIScrollBar _scrollBar;

		[Header("Goods Content")]
		[SerializeField]
		private UITweener _contentTween;

		[SerializeField]
		private UILabel _goodsContent;

		[SerializeField]
		private UIButton _buyBtn;

		private GoodsData _goodsData;

		private void Awake()
		{
			EventDelegate.Add(_buyBtn.onClick, OnBuyClick);
			for (int i = 0; i < itemList.Length; i++)
			{
				UIMallItem component = itemList[i].GetComponent<UIMallItem>();
				component.SetDataInfoFunc(ShowContent);
			}
		}

		protected override void OnDestroy()
		{
			_goodsData = null;
			base.OnDestroy();
		}

		public void Reposition()
		{
			scrollView.ResetPosition();
			grid.Reposition();
		}

		public void SetScrollValue(float value)
		{
			_scrollBar.value = value;
		}

		public void ShowContent(bool isEnable, GoodsData goodsData)
		{
			_goodsData = goodsData;
			_buyBtn.isEnabled = isEnable;
			_goodsContent.text = goodsData.Desc;
			_contentTween.Play(forward: true);
		}

		public void OnBuyClick()
		{
			if (_goodsData.CurrencyType == 0 && BR.Edition == E_Edition.JAPAN)
			{
				BR.GCorePanelMgr.LaunchPanel("panel_age_warning", PanelAnchor.Center, CheckAndBuy, PanelControlOption.ActivePanel);
			}
			else
			{
				RunPay();
			}
		}

		private void CheckAndBuy(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelAgeWarning panel = BR.GCorePanelMgr.GetPanel<PanelAgeWarning>();
			if ((bool)panel)
			{
				panel.CheckAge(RunPay);
			}
		}

		private void RunPay()
		{
			SingletonBase<PlayerMall>.Instance.RequestBuy(_goodsData.Id, _goodsData.BuyTimes, _goodsData.Price, _goodsData.CurrencyType);
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			UIMallItem component = scrollViewItem.GetComponent<UIMallItem>();
			component.SetItem(_panelMall.GoodsDataList[idx]);
		}

		public void ReflashList()
		{
			List<GoodsData> goodsDataList = _panelMall.GoodsDataList;
			if (itemList == null || itemList.Length == 0)
			{
				ShowData(goodsDataList?.Count ?? 0, 6);
				return;
			}
			int num = 0;
			int num2 = goodsDataList?.Count ?? 0;
			for (int i = 0; i < itemList.Length; i++)
			{
				UIMallItem component = itemList[i].GetComponent<UIMallItem>();
				num = itemList[i].Index;
				if (num != -1 && num < num2)
				{
					if (goodsDataList[num] != null)
					{
						component.SetItem(goodsDataList[num]);
					}
				}
				else
				{
					component.gameObject.SetGoActive(bActive: false);
				}
			}
		}
	}
}
