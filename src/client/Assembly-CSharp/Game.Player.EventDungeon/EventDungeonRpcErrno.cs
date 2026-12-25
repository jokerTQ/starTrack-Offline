namespace Game.Player.EventDungeon
{
	public enum EventDungeonRpcErrno
	{
		Success = 0,
		AlreadyUnlock = 1,
		ApNotEnough = 2,
		WrongItemId = 3,
		ItemNotEnough = 4,
		EventAlreadyCreate = 5,
		WrongEventType = 6,
		EventNotExist = 7,
		EventMemberFull = 8,
		AlreadyJoin = 9,
		InviteNotExist = 16,
		InviteNumError = 17,
		WaterNotEnough = 18,
		NotMaster = 19,
		CanNotWithDraw = 20,
		WithDrawFail = 21,
		IllegalBuyEvtApValue = 22,
		EnergyEnough = 23,
		AlreadyClose = 24,
		UnknownError = 254,
		CooldownNotOver = 255
	}
}
