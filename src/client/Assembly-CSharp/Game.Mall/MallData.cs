using System.Collections.Generic;
using BiliSdk;
using Defines;
using Game.Design;
using Game.Player.Mall;
using TitanUtil;

namespace Game.Mall
{
	public class MallData
	{
		private Dictionary<int, List<GoodsData>> mallDataDic = new Dictionary<int, List<GoodsData>>();

		private Dictionary<int, GoodsData> goodsDic = new Dictionary<int, GoodsData>();

		public void SetData(PlayerMall.ValidGoodsDic validGoodsDic)
		{
			mallDataDic.Clear();
			using (Dictionary<int, PlayerMall.ValidGoods>.Enumerator enumerator = validGoodsDic.goodsDic.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int id = enumerator.Current.Value.id;
					int buyTimes = enumerator.Current.Value.buyTimes;
					int handleOrder = enumerator.Current.Value.handleOrder;
					int timeLimitStartingTime = enumerator.Current.Value.timeLimitStartingTime;
					R_DesignMallFormRow row = RTDesignUtil.MallForm.GetRow(id);
					if (!row.IsAvailable())
					{
						Log.Warn("Mall item data null : " + id);
						continue;
					}
					GoodsData goodsData = new GoodsData(row);
					if (goodsDic.ContainsKey(id))
					{
						goodsDic[id] = goodsData;
					}
					else
					{
						goodsDic.Add(id, goodsData);
					}
					goodsData.BuyTimes = buyTimes + handleOrder;
					goodsData.TimeLimitStartingTime = timeLimitStartingTime;
					Insert(goodsData);
				}
			}
		}

		public List<GoodsData> GetPageData(int page)
		{
			if (mallDataDic.TryGetValue(page, out var value))
			{
				if (PlatformGame.game().GameSdkType != GameSdkType.UJMarsOfficial)
				{
					return value;
				}
				if (PlatformGame.game().GameSdkType == GameSdkType.UJMarsOfficial)
				{
					List<GoodsData> list = new List<GoodsData>();
					for (int i = 0; i < value.Count; i++)
					{
						if (value[i].CurrencyType != 0)
						{
							list.Add(value[i]);
						}
					}
					return list;
				}
			}
			return value;
		}

		public GoodsData GetGoodsData(int rowId)
		{
			if (goodsDic.ContainsKey(rowId))
			{
				return goodsDic[rowId];
			}
			Log.Error("Mall item data null : " + rowId);
			return null;
		}

		public string GetGoodsName(int rowId)
		{
			if (goodsDic.ContainsKey(rowId))
			{
				return goodsDic[rowId].Name;
			}
			Log.Error("Mall item data null : " + rowId);
			return "Error Goods";
		}

		public MallPageType GetGoodsageType(int mallId)
		{
			if (goodsDic.ContainsKey(mallId))
			{
				GoodsData goodsData = goodsDic[mallId];
				return (MallPageType)goodsData.Tab;
			}
			return MallPageType.NONE;
		}

		public float GetGoodsScrollValue(int mallId)
		{
			if (goodsDic.ContainsKey(mallId))
			{
				GoodsData goodsData = goodsDic[mallId];
				List<GoodsData> list = mallDataDic[goodsData.Tab];
				int count = list.Count;
				if (count <= 4)
				{
					return 0f;
				}
				if (list.Contains(goodsData))
				{
					int num = list.IndexOf(goodsData);
					int num2 = count - 4;
					if (num >= num2)
					{
						return 1f;
					}
					return (float)num / (float)num2;
				}
			}
			return 0f;
		}

		private void Insert(GoodsData goodsData)
		{
			int tab = goodsData.Tab;
			if (mallDataDic.TryGetValue(tab, out var value))
			{
				value.Add(goodsData);
				value.Sort();
			}
			else
			{
				value = new List<GoodsData>();
				value.Add(goodsData);
				mallDataDic.Add(tab, value);
			}
		}
	}
}
