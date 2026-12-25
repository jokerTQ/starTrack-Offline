using System.Collections.Generic;
using Game.Gui.Component.RewardReport;

namespace Game.Gui.Component.QuickBattle
{
	public class QuickBattleData
	{
		public int Id;

		public string Name = string.Empty;

		public string Description = string.Empty;

		public int Attribute;

		public int Difficulty;

		public string StartBattleText = string.Empty;

		public int DailyTimes = -1;

		public int BattleScore;

		public int Quest;

		public int RewardTextID;

		public int AP;

		public int TotalBattleCount;

		public List<RRewardReport> RewardReportItemList;

		public List<int> RatingAchvs;

		public int RushGift;

		public bool CloseRush;

		public int NormalRushExecuteCount;

		public int MultiRushExecuteCount;

		public int SpecialShowCase;

		public int ConsumItem;

		~QuickBattleData()
		{
			RewardReportItemList = null;
			RatingAchvs = null;
		}
	}
}
