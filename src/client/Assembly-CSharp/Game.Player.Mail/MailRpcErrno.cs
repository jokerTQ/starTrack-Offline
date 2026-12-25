namespace Game.Player.Mail
{
	public enum MailRpcErrno
	{
		Success = 0,
		BackpackIsFull = 17,
		MailExpired = 18,
		MailDoesntExist = 19,
		ItemError = 20,
		MoneyError = 21,
		RoleIsFull = 22,
		UnknownError = 153,
		CooldownNotOver = 255
	}
}
