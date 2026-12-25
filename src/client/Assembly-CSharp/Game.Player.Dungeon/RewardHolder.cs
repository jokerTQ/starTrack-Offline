using System.Collections.Generic;
using Game.Common;
using Game.Core.Common.Json;

namespace Game.Player.Dungeon
{
	public class RewardHolder
	{
		public int ResultId { get; private set; }

		public int GameType { get; private set; }

		public string Rank { get; private set; }

		public ResultData Data { get; private set; }

		public int CashGetStatus { get; private set; }

		public int ResultPrizeType { get; private set; }

		public int ResultPrizeSid { get; private set; }

		public int AirshipXp { get; private set; }

		public int BracerXp { get; private set; }

		public int SectionId { get; private set; }

		public int CashCount { get; private set; }

		public GiftBoxResultInfo GiftBoxResultInfo { get; private set; }

		public GiftBoxResultInfo RankGiftInfo { get; private set; }

		public RewardHolder()
		{
			RankGiftInfo = new GiftBoxResultInfo();
		}

		public void SetData(int cmd, List<int> intargs, List<string> strargs)
		{
			int resultId = intargs[0];
			int sectionId = intargs[1];
			int gameType = intargs[2];
			int cashGetStatus = intargs[3];
			int resultPrizeType = intargs[4];
			int resultPrizeSid = intargs[5];
			int airshipXp = intargs[6];
			int cashCount = intargs[7];
			string rank = strargs[0];
			string text = strargs[1];
			string text2 = strargs[2];
			string text3 = strargs[3];
			Data = null;
			ResultId = resultId;
			Rank = rank;
			SectionId = sectionId;
			GameType = gameType;
			CashGetStatus = cashGetStatus;
			ResultPrizeType = resultPrizeType;
			ResultPrizeSid = resultPrizeSid;
			AirshipXp = airshipXp;
			CashCount = cashCount;
			ResultData obj = null;
			if (text != string.Empty)
			{
				JsonSerializationUtil.DeserializeObject(text, ref obj);
			}
			GiftBoxResultInfo obj2 = null;
			if (text2 != string.Empty)
			{
				JsonSerializationUtil.DeserializeObject(text2, ref obj2);
			}
			GiftBoxResultInfo obj3 = null;
			if (text3 != string.Empty && JsonSerializationUtil.DeserializeObject(text3, ref obj3))
			{
				RankGiftInfo = obj3;
			}
			Data = obj;
			GiftBoxResultInfo = obj2;
			PlayerDungeon.Dispatch(4);
		}

		public bool HasReward()
		{
			return GameType != 0;
		}

		public void ClearReward()
		{
			GameType = 0;
		}
	}
}
