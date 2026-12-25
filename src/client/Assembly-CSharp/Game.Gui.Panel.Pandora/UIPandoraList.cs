using System.Collections.Generic;
using Game.Core.Common;
using Game.Gui.UIBasse;
using Game.Mall;
using Game.Pandora;
using Game.Player.Mall;
using UnityEngine;

namespace Game.Gui.Panel.Pandora
{
	public class UIPandoraList : UICustomListBase
	{
		[Header("Pandora")]
		[SerializeField]
		private PanelPandora _panelPandora;

		public int SelectIndex
		{
			get
			{
				return _panelPandora.SelectIndex;
			}
			set
			{
				_panelPandora.SelectIndex = value;
			}
		}

		public void UpdateSelected()
		{
			for (int i = 0; i < itemList.Length; i++)
			{
				itemList[i].GetComponent<UIPandoraItem>().SetSelected();
			}
		}

		public bool IsNotifierShow(int index)
		{
			switch (_panelPandora.PageType)
			{
			case PageType.ACTION:
			{
				List<PandoraActionData> actionList = SingletonBase<PandoraManager>.Instance.ActionList;
				if (SingletonBase<PandoraManager>.Instance.Notifiers.actionDic.ContainsKey(actionList[index].title))
				{
					return SingletonBase<PandoraManager>.Instance.Notifiers.actionDic[actionList[index].title];
				}
				SingletonBase<PandoraManager>.Instance.LoadNotifierData();
				return true;
			}
			case PageType.BULLETIN:
			{
				List<PandoraBoardData> boardList = SingletonBase<PandoraManager>.Instance.BoardList;
				if (SingletonBase<PandoraManager>.Instance.Notifiers.boardDic.ContainsKey(boardList[index].title))
				{
					return SingletonBase<PandoraManager>.Instance.Notifiers.boardDic[boardList[index].title];
				}
				SingletonBase<PandoraManager>.Instance.LoadNotifierData();
				return true;
			}
			case PageType.DAYRECHARGE:
			{
				List<GoodsData> pageData = SingletonBase<PlayerMall>.Instance.MallData.GetPageData(2);
				return pageData[index].BuyTimes == 0;
			}
			case PageType.ACCRECHARGE:
				return SingletonBase<PandoraManager>.Instance.IncentiveMailsData.ContainsKey(index);
			default:
				return false;
			}
		}

		public void ReflashList()
		{
			for (int i = 0; i < itemList.Length; i++)
			{
				UIPandoraItem component = itemList[i].GetComponent<UIPandoraItem>();
				int index = itemList[i].Index;
				switch (_panelPandora.PageType)
				{
				case PageType.ACTION:
				{
					List<PandoraActionData> actionList = SingletonBase<PandoraManager>.Instance.ActionList;
					if (actionList == null || i == actionList.Count)
					{
						return;
					}
					component.SetItem(index, actionList[index].titleType, actionList[index].title);
					break;
				}
				case PageType.BULLETIN:
				{
					List<PandoraBoardData> boardList = SingletonBase<PandoraManager>.Instance.BoardList;
					if (boardList == null || i == boardList.Count)
					{
						return;
					}
					component.SetItem(index, boardList[index].titleType, boardList[index].title);
					break;
				}
				case PageType.DAYRECHARGE:
				{
					List<GoodsData> pageData = SingletonBase<PlayerMall>.Instance.MallData.GetPageData(2);
					if (pageData == null || i == pageData.Count)
					{
						return;
					}
					int tagType2 = ((SingletonBase<PlayerMall>.Instance.MallData.GetGoodsData(pageData[i].Id).BuyTimes != 0) ? 4 : 0);
					component.SetItem(index, tagType2, pageData[index].Name);
					break;
				}
				case PageType.ACCRECHARGE:
				{
					List<PandoraIncentiveData> incentiveList = SingletonBase<PandoraManager>.Instance.IncentiveList;
					if (incentiveList == null || i == incentiveList.Count)
					{
						return;
					}
					string key = incentiveList[index].group.ToString();
					bool flag = false;
					if (SingletonBase<PandoraManager>.Instance.GetIncentiveRecord != null && SingletonBase<PandoraManager>.Instance.GetIncentiveRecord.ContainsKey(key))
					{
						flag = incentiveList[index].purchase <= SingletonBase<PandoraManager>.Instance.GetIncentiveRecord[key];
					}
					int tagType = (flag ? 5 : 0);
					string itemTitle = incentiveList[index].title.ToString();
					component.SetItem(index, tagType, itemTitle);
					break;
				}
				}
			}
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			UIPandoraItem component = scrollViewItem.GetComponent<UIPandoraItem>();
			switch (_panelPandora.PageType)
			{
			case PageType.ACTION:
			{
				List<PandoraActionData> actionList = SingletonBase<PandoraManager>.Instance.ActionList;
				component.SetItem(idx, actionList[idx].titleType, actionList[idx].title);
				break;
			}
			case PageType.BULLETIN:
			{
				List<PandoraBoardData> boardList = SingletonBase<PandoraManager>.Instance.BoardList;
				component.SetItem(idx, boardList[idx].titleType, boardList[idx].title);
				break;
			}
			case PageType.DAYRECHARGE:
			{
				List<GoodsData> pageData = SingletonBase<PlayerMall>.Instance.MallData.GetPageData(2);
				int tagType2 = ((SingletonBase<PlayerMall>.Instance.MallData.GetGoodsData(pageData[SelectIndex].Id).BuyTimes != 0) ? 4 : 0);
				component.SetItem(idx, tagType2, pageData[idx].Name);
				break;
			}
			case PageType.ACCRECHARGE:
			{
				List<PandoraIncentiveData> incentiveList = SingletonBase<PandoraManager>.Instance.IncentiveList;
				string key = incentiveList[idx].group.ToString();
				bool flag = false;
				if (SingletonBase<PandoraManager>.Instance.GetIncentiveRecord != null && SingletonBase<PandoraManager>.Instance.GetIncentiveRecord.ContainsKey(key))
				{
					flag = incentiveList[idx].purchase <= SingletonBase<PandoraManager>.Instance.GetIncentiveRecord[key];
				}
				int tagType = (flag ? 5 : 0);
				string itemTitle = incentiveList[idx].title.ToString();
				component.SetItem(idx, tagType, itemTitle);
				break;
			}
			}
		}
	}
}
