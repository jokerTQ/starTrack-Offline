namespace Game.Player.Redeem
{
	public enum RedeemRpcErrno
	{
		Success = 1,
		WrongSerialNumber = 2,
		AlreadyRedeem = 3,
		Overtime = 4,
		MailFail = 5,
		CooldownNotOver = 255
	}
}
