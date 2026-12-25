using System;
using Game.Design;

namespace Game.Mall
{
	public class GoodsData : IComparable<GoodsData>
	{
		public int Id { get; private set; }

		public int Tab { get; private set; }

		public int Sort { get; private set; }

		public string EndTime { get; private set; }

		public int TimesLimited { get; set; }

		public int ResetType { get; private set; }

		public string Name { get; private set; }

		public int GoodsBox { get; private set; }

		public int CurrencyType { get; private set; }

		public int Price { get; private set; }

		public string RegistrationId { get; private set; }

		public int BonusMailId { get; private set; }

		public string TagText { get; private set; }

		public int Icon { get; private set; }

		public string Desc { get; private set; }

		public int BuyTimes { get; set; }

		public string Banner { get; private set; }

		public int BannerVer { get; private set; }

		public int TriggerId { get; private set; }

		public int HoldTime { get; private set; }

		public int TimeLimitStartingTime { get; set; }

		public GoodsData(R_DesignMallFormRow data)
		{
			Id = data.Id;
			Tab = data.Tab;
			Sort = data.Sort;
			EndTime = data.EndTime;
			TimesLimited = data.TimesLimited;
			ResetType = data.ResetType;
			Name = data.Name;
			GoodsBox = data.GoodsBox;
			CurrencyType = data.CurrencyType;
			Price = data.Price;
			RegistrationId = data.RegistrationId;
			BonusMailId = data.BonusMailId;
			TagText = data.TagText;
			Icon = data.Icon;
			Desc = data.Desc;
			BuyTimes = 0;
			Banner = data.Banner;
			BannerVer = data.BannerVer;
			TriggerId = data.TriggerId;
			HoldTime = data.HoldingTime;
			TimeLimitStartingTime = 0;
		}

		public GoodsData(GoodsData data)
		{
			Id = data.Id;
			Tab = data.Tab;
			Sort = data.Sort;
			EndTime = data.EndTime;
			TimesLimited = data.TimesLimited;
			ResetType = data.ResetType;
			Name = data.Name;
			GoodsBox = data.GoodsBox;
			CurrencyType = data.CurrencyType;
			Price = data.Price;
			RegistrationId = data.RegistrationId;
			BonusMailId = data.BonusMailId;
			TagText = data.TagText;
			Icon = data.Icon;
			Desc = data.Desc;
			BuyTimes = 0;
			Banner = data.Banner;
			BannerVer = data.BannerVer;
			TriggerId = data.TriggerId;
			HoldTime = data.HoldTime;
			TimeLimitStartingTime = 0;
		}

		public GoodsData Clone()
		{
			return new GoodsData(this);
		}

		public int CompareTo(GoodsData goodsData)
		{
			return Sort.CompareTo(goodsData.Sort);
		}
	}
}
