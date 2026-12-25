using System.Collections.Generic;
using rpc;

namespace TitanStack
{
	public class ServerRpc
	{
		private static void send(Rpc r)
		{
			StackCore.Instance.SendRpc(r);
		}

		public static void PlayerAchievementServerCmd(uint p1, ulong p2, uint p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1643874574;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint64(r, p2);
			RpcUtil.push_uint32(r, p3);
			send(r);
		}

		public static void PlayerAirshipServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = 1644719283;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerArenaServerCmd(uint p1, uint p2, List<int> p3, List<string> p4)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1408668848;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32(r, p2);
			RpcUtil.push_sint32_array(r, p3);
			RpcUtil.push_string_array(r, p4);
			send(r);
		}

		public static void PlayerBackpackServerCmd(uint p1, ulong p2, List<uint> p3, List<string> p4)
		{
			Rpc rpc = new Rpc();
			rpc.index = -989155242;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint64(r, p2);
			RpcUtil.push_uint32_array(r, p3);
			RpcUtil.push_string_array(r, p4);
			send(r);
		}

		public static void PlayerBattleServerCmd(uint p1, List<int> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -93489762;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_sint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerBeginnerCarnivalServerCmd(uint p1, ulong p2, List<uint> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1932202340;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint64(r, p2);
			RpcUtil.push_uint32_array(r, p3);
			send(r);
		}

		public static void PlayerCampingServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -803102082;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerChallengeServerCmd(uint p1, List<int> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -689054784;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_sint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerChatRoomServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = 979403744;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerConqueringServerCmd(uint p1, ulong p2, List<uint> p3, List<string> p4)
		{
			Rpc rpc = new Rpc();
			rpc.index = 1595215985;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint64(r, p2);
			RpcUtil.push_uint32_array(r, p3);
			RpcUtil.push_string_array(r, p4);
			send(r);
		}

		public static void PlayerCurrencyServerCmd(uint p1)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1121954326;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			send(r);
		}

		public static void PlayerDungeonServerCmd(int p1, List<int> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = 1849859317;
			Rpc r = rpc;
			RpcUtil.push_sint32(r, p1);
			RpcUtil.push_sint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerEndlessTowerServerCmd(int p1, List<int> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = 893227092;
			Rpc r = rpc;
			RpcUtil.push_sint32(r, p1);
			RpcUtil.push_sint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerEnergyServerCmd(uint p1)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1343753489;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			send(r);
		}

		public static void PlayerEventDungeonServerCmd(uint p1, ulong p2, List<uint> p3, List<string> p4)
		{
			Rpc rpc = new Rpc();
			rpc.index = 939932289;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint64(r, p2);
			RpcUtil.push_uint32_array(r, p3);
			RpcUtil.push_string_array(r, p4);
			send(r);
		}

		public static void PlayerExpeditionServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = 590717105;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerExplorationServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = 83450899;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerFriendServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1174750078;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerGachaServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = 1519289681;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerGeneralServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = 1303903563;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerGiftPackageServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -942494894;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerGmServerCmd(string p1, List<string> p2)
		{
			Rpc rpc = new Rpc();
			rpc.index = 278715080;
			Rpc r = rpc;
			RpcUtil.push_string(r, p1);
			RpcUtil.push_string_array(r, p2);
			send(r);
		}

		public static void PlayerGuildServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1829299782;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerLevelServerCmd(uint p1)
		{
			Rpc rpc = new Rpc();
			rpc.index = 2145290353;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			send(r);
		}

		public static void PlayerLimitedRewardServerCmd(uint p1, ulong p2, List<uint> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -974898706;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint64(r, p2);
			RpcUtil.push_uint32_array(r, p3);
			send(r);
		}

		public static void PlayerLoginBonusServerCmd(uint p1, ulong p2, List<uint> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -32111316;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint64(r, p2);
			RpcUtil.push_uint32_array(r, p3);
			send(r);
		}

		public static void PlayerMailServerCmd(uint p1, ulong p2, List<uint> p3, List<string> p4)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1839576377;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint64(r, p2);
			RpcUtil.push_uint32_array(r, p3);
			RpcUtil.push_string_array(r, p4);
			send(r);
		}

		public static void PlayerMallServerCmd(int p1, List<int> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -485628283;
			Rpc r = rpc;
			RpcUtil.push_sint32(r, p1);
			RpcUtil.push_sint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerMarketServerCmd(uint p1, List<uint> p2)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1012019456;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			send(r);
		}

		public static void PlayerMonsterBookServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -238608818;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerNotificationServerCmd(uint p1, ulong p2, List<uint> p3, List<string> p4)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1160966477;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint64(r, p2);
			RpcUtil.push_uint32_array(r, p3);
			RpcUtil.push_string_array(r, p4);
			send(r);
		}

		public static void PlayerOrbmentServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = 1311801784;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerProgressiveDataServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = 1400804080;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerQuestServerCmd(uint p1, List<uint> p2)
		{
			Rpc rpc = new Rpc();
			rpc.index = 321753604;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			send(r);
		}

		public static void PlayerRaidServerCmd(int p1, List<int> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = 318405084;
			Rpc r = rpc;
			RpcUtil.push_sint32(r, p1);
			RpcUtil.push_sint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerRankingServerCmd(uint p1, List<int> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1212075565;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_sint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerRedeemServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -326951694;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerRefereeServerCmd(int p1, List<int> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1369679683;
			Rpc r = rpc;
			RpcUtil.push_sint32(r, p1);
			RpcUtil.push_sint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerRoleServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = 1700687294;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerRoleShopServerCmd(uint p1, List<uint> p2)
		{
			Rpc rpc = new Rpc();
			rpc.index = 730053871;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			send(r);
		}

		public static void PlayerSessionServerCmd(uint p1, ulong p2)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1862137685;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint64(r, p2);
			send(r);
		}

		public static void PlayerShopServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1808436967;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerStarPlateServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1876946172;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerStarStoneServerCmd(uint p1, List<uint> p2, List<string> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1490219975;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			RpcUtil.push_string_array(r, p3);
			send(r);
		}

		public static void PlayerStatusServerCmd(uint p1)
		{
			Rpc rpc = new Rpc();
			rpc.index = -1278837488;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			send(r);
		}

		public static void PlayerTrainingEventServerCmd(uint p1, ulong p2, List<uint> p3)
		{
			Rpc rpc = new Rpc();
			rpc.index = 561375307;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint64(r, p2);
			RpcUtil.push_uint32_array(r, p3);
			send(r);
		}

		public static void PlayerTriggerServerCmd(uint p1, List<uint> p2)
		{
			Rpc rpc = new Rpc();
			rpc.index = 1169137868;
			Rpc r = rpc;
			RpcUtil.push_uint32(r, p1);
			RpcUtil.push_uint32_array(r, p2);
			send(r);
		}
	}
}
