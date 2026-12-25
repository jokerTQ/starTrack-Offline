using TitanUtil;

namespace TitanStack
{
	public sealed class ClientRpc : ClientRpcBase
	{
		protected override ClientRpcRTBase lookup(int index)
		{
			switch (index)
			{
			case 1457957215:
				return new PlayerAPKNotiClientCmd();
			case -1616119452:
				return new PlayerAchievementClientCmd();
			case 1671947045:
				return new PlayerAirshipClientCmd();
			case -1381571386:
				return new PlayerArenaClientCmd();
			case -995803200:
				return new PlayerBackpackClientCmd();
			case -71108088:
				return new PlayerBattleClientCmd();
			case -1921294070:
				return new PlayerBeginnerCarnivalClientCmd();
			case -779211288:
				return new PlayerCampingClientCmd();
			case -683518890:
				return new PlayerChallengeClientCmd();
			case 1003424886:
				return new PlayerChatRoomClientCmd();
			case 1589288935:
				return new PlayerConqueringClientCmd();
			case -1131423108:
				return new PlayerCurrencyClientCmd();
			case 1877807971:
				return new PlayerDungeonClientCmd();
			case 881991618:
				return new PlayerEndlessTowerClientCmd();
			case -1370980999:
				return new PlayerEnergyClientCmd();
			case 967423255:
				return new PlayerEventDungeonClientCmd();
			case 580529959:
				return new PlayerExpeditionClientCmd();
			case 89576325:
				return new PlayerExplorationClientCmd();
			case -1202375916:
				return new PlayerFriendClientCmd();
			case 1528892103:
				return new PlayerGachaClientCmd();
			case 1276670685:
				return new PlayerGeneralClientCmd();
			case -964877116:
				return new PlayerGiftPackageClientCmd();
			case 288576862:
				return new PlayerGmClientCmd();
			case -1822910932:
				return new PlayerGuildClientCmd();
			case 2121336807:
				return new PlayerLevelClientCmd();
			case -1001671048:
				return new PlayerLimitedRewardClientCmd();
			case -4617542:
				return new PlayerLoginBonusClientCmd();
			case -1812609711:
				return new PlayerMailClientCmd();
			case -492672749:
				return new PlayerMallClientCmd();
			case -1040039786:
				return new PlayerMarketClientCmd();
			case -261582376:
				return new PlayerMonsterBookClientCmd();
			case -1151172315:
				return new PlayerNotificationClientCmd();
			case 1335823918:
				return new PlayerOrbmentClientCmd();
			case 1389436262:
				return new PlayerProgressiveDataClientCmd();
			case 310517138:
				return new PlayerQuestClientCmd();
			case 324400714:
				return new PlayerRaidClientCmd();
			case -1234256315:
				return new PlayerRankingClientCmd();
			case -315845788:
				return new PlayerRedeemClientCmd();
			case -1342974165:
				return new PlayerRefereeClientCmd();
			case 1693573672:
				return new PlayerRoleClientCmd();
			case 707539833:
				return new PlayerRoleShopClientCmd();
			case -1867675843:
				return new PlayerSessionClientCmd();
			case -1785004401:
				return new PlayerShopClientCmd();
			case -1852859246:
				return new PlayerStarPlateClientCmd();
			case -1501396049:
				return new PlayerStarStoneClientCmd();
			case -1301679482:
				return new PlayerStatusClientCmd();
			case 551184349:
				return new PlayerTrainingEventClientCmd();
			case 1140862810:
				return new PlayerTriggerClientCmd();
			default:
				Log.Warn("unknown client rpc ({0})", index);
				return null;
			}
		}
	}
}
