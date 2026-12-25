using System.Collections.Generic;
using Game.Design;

namespace Game.Player.MonsterBook
{
	public class CombatRecordData
	{
		public int totalCombatTimes;

		public int commonCombatTimes;

		public int breachTimes;

		public int victoryTimes;

		public int dungeonTimes;

		public int bossTimes;

		public int ambushTimes;

		public int initiativeTimes;

		public int enemyAmbushTimes;

		public int SBreakTimes;

		public int evadeTimes;

		public int disarmTimes;

		public int arenaTimes;

		public int arenaWins;

		public int arenaHighRank;

		public int recordNumber;

		public int totalRecordNumber;

		public CombatRecordData()
		{
			totalCombatTimes = 0;
			commonCombatTimes = 0;
			breachTimes = 0;
			victoryTimes = 0;
			dungeonTimes = 0;
			bossTimes = 0;
			ambushTimes = 0;
			initiativeTimes = 0;
			enemyAmbushTimes = 0;
			SBreakTimes = 0;
			evadeTimes = 0;
			disarmTimes = 0;
			arenaTimes = 0;
			arenaWins = 0;
			arenaHighRank = 0;
			recordNumber = 0;
			totalRecordNumber = RTDesignUtil.BooktabsForm.BooktabsNumber[3];
		}

		public void SetData(List<int> data)
		{
			if (data.Count == 15)
			{
				totalCombatTimes = data[0];
				commonCombatTimes = data[1];
				breachTimes = data[2];
				victoryTimes = data[3];
				dungeonTimes = data[4];
				bossTimes = data[5];
				ambushTimes = data[6];
				initiativeTimes = data[7];
				enemyAmbushTimes = data[8];
				SBreakTimes = data[9];
				evadeTimes = data[10];
				disarmTimes = data[11];
				arenaTimes = data[12];
				arenaWins = data[13];
				arenaHighRank = data[14];
			}
		}

		public void AddData(List<int> data)
		{
			if (data.Count == 15)
			{
				totalCombatTimes += data[0];
				commonCombatTimes += data[1];
				breachTimes += data[2];
				victoryTimes += data[3];
				dungeonTimes += data[4];
				bossTimes += data[5];
				ambushTimes += data[6];
				initiativeTimes += data[7];
				enemyAmbushTimes += data[8];
				SBreakTimes += data[9];
				evadeTimes += data[10];
				disarmTimes += data[11];
				arenaTimes += data[12];
				arenaWins += data[13];
				int num = data[14];
				if (num != 0)
				{
					arenaHighRank = num;
				}
			}
		}

		public void AddRecordNumber(int addNumber)
		{
			recordNumber += addNumber;
		}
	}
}
