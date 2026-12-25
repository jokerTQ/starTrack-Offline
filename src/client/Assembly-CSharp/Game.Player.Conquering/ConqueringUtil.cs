using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Role;
using TitanUtil;

namespace Game.Player.Conquering
{
	public static class ConqueringUtil
	{
		public static bool IsStageCleared(int stageID)
		{
			return SingletonBase<PlayerConquering>.Instance.Stage >= stageID;
		}

		public static bool IsRewardReceived(int rewardID)
		{
			return SingletonBase<PlayerConquering>.Instance.Reward >= rewardID;
		}

		public static bool IsStageStartable(int stageID)
		{
			int stageWave = SingletonBase<PlayerConquering>.Instance.StageWave;
			Dictionary<int, DesignConqueringData> waveDictionary = RTDesignUtil.ConqueringForm.GetWaveDictionary(stageWave);
			if (stageID <= 0 || stageID > waveDictionary.Count)
			{
				return false;
			}
			bool result = false;
			int num = stageID - 1;
			int num2 = stageID - 1;
			if (!IsStageCleared(stageID) && (num <= 0 || IsStageCleared(num)) && (num2 <= 0 || IsRewardReceived(num2)))
			{
				result = true;
			}
			return result;
		}

		public static bool IsRewardReceivable(int rewardID)
		{
			bool result = false;
			int num = rewardID - 1;
			if (!IsRewardReceived(rewardID) && (num <= 0 || IsRewardReceived(num)) && (rewardID <= 0 || IsStageCleared(rewardID)))
			{
				result = true;
			}
			return result;
		}

		public static bool IsRoleAttendable(string roleUID)
		{
			RoleData value = SingletonBase<PlayerRole>.Instance.GetRole(roleUID);
			if (value == null)
			{
				SingletonBase<PlayerConquering>.Instance.RoleHelperData.TryGetValue(roleUID, out value);
			}
			if (value == null)
			{
				Log.Warn("Invalid role UID {0}", roleUID);
				return false;
			}
			if (value.Rarity < 4)
			{
				Log.Warn("Rarity({0}) of role {1} is not enough to attend conquering", value.Rarity, roleUID);
				return false;
			}
			if (SingletonBase<PlayerConquering>.Instance.RoleStatus.ContainsKey(roleUID) && SingletonBase<PlayerConquering>.Instance.RoleStatus[roleUID].hp <= 0)
			{
				Log.Warn("Role {0} has been knocked out", roleUID);
				return false;
			}
			return true;
		}

		public static bool IsTeamEdittable()
		{
			return SingletonBase<PlayerConquering>.Instance.ChallengedCount <= 0;
		}

		public static int GetStageIconID(int stageID)
		{
			int stageWave = SingletonBase<PlayerConquering>.Instance.StageWave;
			DesignConqueringData conqueringStageData = RTDesignUtil.ConqueringForm.GetConqueringStageData(stageWave, stageID);
			if (conqueringStageData == null)
			{
				Log.Warn("Invalid conquering waveID :{0}  stage ID: {1}", stageWave, stageID);
			}
			return conqueringStageData.stageIcon;
		}

		public static int GetRewardBoxCloseIconID(int stageID)
		{
			int stageWave = SingletonBase<PlayerConquering>.Instance.StageWave;
			DesignConqueringData conqueringStageData = RTDesignUtil.ConqueringForm.GetConqueringStageData(stageWave, stageID);
			if (conqueringStageData == null)
			{
				Log.Warn("Invalid conquering waveID :{0}  stage ID: {1}", stageWave, stageID);
			}
			return conqueringStageData.rewardBoxCloseIcon;
		}

		public static int GetRewardBoxOpenIconID(int stageID)
		{
			int stageWave = SingletonBase<PlayerConquering>.Instance.StageWave;
			DesignConqueringData conqueringStageData = RTDesignUtil.ConqueringForm.GetConqueringStageData(stageWave, stageID);
			if (conqueringStageData == null)
			{
				Log.Warn("Invalid conquering waveID :{0}  stage ID: {1}", stageWave, stageID);
			}
			return conqueringStageData.rewardBoxOpenIcon;
		}

		public static ConqueringMobType GetStageMobType(int stageID)
		{
			int stageWave = SingletonBase<PlayerConquering>.Instance.StageWave;
			DesignConqueringData conqueringStageData = RTDesignUtil.ConqueringForm.GetConqueringStageData(stageWave, stageID);
			if (conqueringStageData == null)
			{
				Log.Warn("Invalid conquering waveID :{0}  stage ID: {1}", stageWave, stageID);
			}
			return (ConqueringMobType)conqueringStageData.mobType;
		}

		public static int GetRewardGiftBoxID(int stageID)
		{
			return SingletonBase<PlayerConquering>.Instance.EnemyData[stageID - 1].giftBox;
		}

		public static Dictionary<int, DesignConqueringData> GetNowWaveStageData()
		{
			int stageWave = SingletonBase<PlayerConquering>.Instance.StageWave;
			return RTDesignUtil.ConqueringForm.GetWaveDictionary(stageWave);
		}

		public static int GetNowWaveStageCount()
		{
			return GetNowWaveStageData().Count;
		}

		public static ConqueringRivalInfo GetStageRivalInfo(int stageID)
		{
			ConqueringRivalInfo conqueringRivalInfo = new ConqueringRivalInfo();
			if (SingletonBase<PlayerConquering>.Instance.EnemyData.Count < stageID)
			{
				return conqueringRivalInfo;
			}
			PlayerConquering.ConqueringEnemyData conqueringEnemyData = SingletonBase<PlayerConquering>.Instance.EnemyData[stageID - 1];
			conqueringRivalInfo.RoleIDs = conqueringEnemyData.roles;
			conqueringRivalInfo.RoleLevels = conqueringEnemyData.levels;
			conqueringRivalInfo.CombatScore = conqueringEnemyData.score;
			conqueringRivalInfo.StageID = stageID;
			return conqueringRivalInfo;
		}
	}
}
