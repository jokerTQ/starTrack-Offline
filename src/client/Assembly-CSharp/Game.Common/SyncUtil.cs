using System.Collections.Generic;
using Defines;
using Game.BiliSdk;
using Game.Core.Async;
using Game.Core.Common;
using Game.Player.Achievement;
using Game.Player.Airship;
using Game.Player.Arena;
using Game.Player.Backpack;
using Game.Player.ChatRoom;
using Game.Player.Conquering;
using Game.Player.Currency;
using Game.Player.EndlessTower;
using Game.Player.Energy;
using Game.Player.Expedition;
using Game.Player.Exploration;
using Game.Player.Friend;
using Game.Player.Gacha;
using Game.Player.General;
using Game.Player.Guild;
using Game.Player.Level;
using Game.Player.LimitedReward;
using Game.Player.LoginBonus;
using Game.Player.Mail;
using Game.Player.Mall;
using Game.Player.MonsterBook;
using Game.Player.Notification;
using Game.Player.Orbment;
using Game.Player.ProgressiveData;
using Game.Player.Quest;
using Game.Player.Role;
using Game.Player.Shop;
using Game.Player.Status;
using Game.Player.TrainingEvent;
using MovementEffects;
using UnityEngine;

namespace Game.Common
{
	public static class SyncUtil
	{
		private const float _SYNC_CMD_TIMEOUT = 0f;

		private const float _SYNC_CMD_PROBING_IVAL = 5f;

		public static IEnumerator<float> SyncWithServer()
		{
			SingletonBase<PlayerChatRoom>.Touch();
			BiliApis.GameEvent(GameEvent.SyncWithServer);
			HashSet<KeyValuePair<string, AsyncOpBase>> cmdSynced = new HashSet<KeyValuePair<string, AsyncOpBase>>();
			List<KeyValuePair<string, AsyncOpBase>> tList = GetSyncCmds();
			for (int i = 0; i < tList.Count; i++)
			{
				KeyValuePair<string, AsyncOpBase> cmd = tList[i];
				using (AsyncOpBase op = cmd.Value)
				{
					float time = Time.realtimeSinceStartup;
					while (!op.IsDone)
					{
						if (Time.realtimeSinceStartup - time > 5f)
						{
							time = Time.realtimeSinceStartup;
							Debug.LogWarning($"SceneSync:SyncProcedure: Subsystem '{cmd.Key.ToString()}' still in syncing...");
						}
						yield return Timing.WaitForOneFrame;
					}
					if (op.Error != null)
					{
						Debug.LogError("SceneSync:SyncProcedure: " + op.Error.ToString());
						CommonUtil.ShowErrorMsgAndReturnInit(1);
						break;
					}
					if (!cmdSynced.Contains(cmd))
					{
						cmdSynced.Add(cmd);
						if (BR.GDeveLog)
						{
							Debug.Log($"SceneSync:SyncProcedure: Subsystem '{cmd.Key.ToString()}' synced");
						}
					}
				}
			}
		}

		public static void BiliStartGame()
		{
			if (!CommonUtil.BiliSDKEnabled())
			{
				return;
			}
			string uid = BR.GPlayerAcc.BiliLoginData.uid;
			int lv = SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player).Lv;
			long int64HashCode = CommonUtil.GetInt64HashCode(CommonUtil.SpliteAndCombine(SingletonBase<PlayerGeneral>.Instance.Uid));
			int balance = (int)SingletonBase<PlayerCurrency>.Instance.Balance(Game.Player.Currency.CurrencyType.Cash);
			int firstLoginTime = SingletonBase<PlayerGeneral>.Instance.FirstLoginTime;
			int lastLvUpTime = SingletonBase<PlayerGeneral>.Instance.LastLvUpTime;
			if (SingletonBase<PlayerGeneral>.Instance.IsFirstLogin)
			{
				if (BR.GPlayerAcc.GameSdkType == GameSdkType.BiliUO)
				{
					BiliApis.CreateRole(uid, int64HashCode.ToString(), lv, balance, firstLoginTime, lastLvUpTime);
				}
				else
				{
					BiliApis.CreateRole(uid, uid, lv, balance, firstLoginTime, lastLvUpTime);
				}
			}
			BiliApis.NotifyZone(uid, uid);
			BiliApis.ChooseServer(int64HashCode, uid, lv, balance, firstLoginTime, lastLvUpTime);
		}

		public static void UJMarsStartGame()
		{
		}

		private static List<KeyValuePair<string, AsyncOpBase>> GetSyncCmds()
		{
			float timeout = 0f;
			List<KeyValuePair<string, AsyncOpBase>> list = new List<KeyValuePair<string, AsyncOpBase>>();
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerAchievement).Name, SingletonBase<PlayerAchievement>.Instance.RequestRoleExchangeData(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerAirship).Name, SingletonBase<PlayerAirship>.Instance.SendSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerArena).Name, SingletonBase<PlayerArena>.Instance.SendSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerBackpack).Name, SingletonBase<PlayerBackpack>.Instance.SendBackpackReq()));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerBackpack).Name, SingletonBase<PlayerBackpack>.Instance.SendEnchantTimesReq()));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerCurrency).Name, SingletonBase<PlayerCurrency>.Instance.SendSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerEnergy).Name, SingletonBase<PlayerEnergy>.Instance.SendSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerExpedition).Name, SingletonBase<PlayerExpedition>.Instance.SendSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerExploration).Name, SingletonBase<PlayerExploration>.Instance.SendSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerGacha).Name, SingletonBase<PlayerGacha>.Instance.SendGachaHistoryReq()));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerGacha).Name, SingletonBase<PlayerGacha>.Instance.SendGachaDataReq()));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerGeneral).Name, SingletonBase<PlayerGeneral>.Instance.SendSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerGuild).Name, SingletonBase<PlayerGuild>.Instance.SendSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerLevel).Name, SingletonBase<PlayerLevel>.Instance.SendSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerLimitedReward).Name, SingletonBase<PlayerLimitedReward>.Instance.SendSyncReq(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerMonsterBook).Name, SingletonBase<PlayerMonsterBook>.Instance.SendMeetListSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerMonsterBook).Name, SingletonBase<PlayerMonsterBook>.Instance.SendWatchListSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerMonsterBook).Name, SingletonBase<PlayerMonsterBook>.Instance.SendCombatInfoSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerOrbment).Name, SingletonBase<PlayerOrbment>.Instance.SendSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerQuest).Name, SingletonBase<PlayerQuest>.Instance.SendSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerRole).Name, SingletonBase<PlayerRole>.Instance.RequestServerSyncData(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerStatus).Name, SingletonBase<PlayerStatus>.Instance.SendSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerShop).Name, SingletonBase<PlayerShop>.Instance.SendBuyApTimesCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerFriend).Name, SingletonBase<PlayerFriend>.Instance.SendSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerMail).Name, SingletonBase<PlayerMail>.Instance.SendMailCountReq()));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerMall).Name, SingletonBase<PlayerMall>.Instance.SendSyncCmd(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerLoginBonus).Name, SingletonBase<PlayerLoginBonus>.Instance.SendSyncReq(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerAchievement).Name, SingletonBase<PlayerAchievement>.Instance.RequestInitData(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerNotification).Name, SingletonBase<PlayerNotification>.Instance.SendSyncReq(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerTrainingEvent).Name, SingletonBase<PlayerTrainingEvent>.Instance.SendSyncReq(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerConquering).Name, SingletonBase<PlayerConquering>.Instance.SendSyncReq(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerProgressiveData).Name, SingletonBase<PlayerProgressiveData>.Instance.SendSyncReq(timeout)));
			list.Add(new KeyValuePair<string, AsyncOpBase>(typeof(PlayerEndlessTower).Name, SingletonBase<PlayerEndlessTower>.Instance.SendSyncReq(timeout)));
			return list;
		}
	}
}
