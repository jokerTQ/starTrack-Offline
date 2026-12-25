using System;
using System.Collections.Generic;
using Game.Common;
using Game.Player.Role;

namespace Game.Player.Battle
{
	public class BattleCmd : IDisposable
	{
		public int skillId;

		public Point movePosition;

		public SpellingInfo spellingInfo;

		public List<BattleAttackInfo> battleAttackInfo = new List<BattleAttackInfo>();

		public List<BattleAttackInfo> battleTickInfo = new List<BattleAttackInfo>();

		public List<StatusData> statusData;

		public ATBonusData aTBonusData;

		public int eventType;

		public void Dispose()
		{
			movePosition = null;
			spellingInfo = null;
			if (battleAttackInfo != null && battleAttackInfo.Count > 0)
			{
				for (int i = 0; i < battleAttackInfo.Count; i++)
				{
					if (battleAttackInfo[i] != null)
					{
						battleAttackInfo[i].Dispose();
					}
				}
				battleAttackInfo.Clear();
			}
			battleAttackInfo = null;
			if (battleTickInfo != null && battleTickInfo.Count > 0)
			{
				for (int j = 0; j < battleTickInfo.Count; j++)
				{
					if (battleTickInfo[j] != null)
					{
						battleTickInfo[j].Dispose();
					}
				}
				battleTickInfo.Clear();
			}
			battleTickInfo = null;
			if (statusData != null && statusData.Count > 0)
			{
				for (int k = 0; k < statusData.Count; k++)
				{
					if (statusData[k] != null)
					{
						statusData[k].Dispose();
					}
				}
				statusData.Clear();
			}
			statusData = null;
			aTBonusData = null;
		}
	}
}
