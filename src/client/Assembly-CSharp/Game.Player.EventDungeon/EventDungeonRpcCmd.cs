namespace Game.Player.EventDungeon
{
	public enum EventDungeonRpcCmd
	{
		PublicEventListReq = 17,
		PublicEventListRply = 18,
		PrivateEventListReq = 19,
		PrivateEventListRply = 20,
		DungeonUnlockReq = 21,
		DungeonUnlockRply = 22,
		CreatePrivateEventReq = 23,
		CreatePrivateEventRply = 24,
		InviteFriendsReq = 25,
		InviteFriendsRply = 32,
		JoinPrivateEventReq = 33,
		JoinPrivateEventRply = 34,
		StartBonusReq = 35,
		StartBonusRply = 36,
		StartEventDungeonReq = 37,
		StartEventDungeonRply = 38,
		UpdateBuyEvtApTimesRply = 40,
		BuyEvtApReq = 41,
		BuyEvtApRply = 48
	}
}
