namespace Game.Player.Gacha
{
	public enum GachaErrno
	{
		Success = 0,
		NotInTime = 1,
		WrongGachaMethod = 2,
		NotEnoughMoney = 3,
		RandomGachaIdError = 4,
		RandomRoleIdError = 5,
		WithdrawError = 6,
		RolesIsOverflow = 7,
		NotGetAllRoles = 8,
		WithoutLastOne = 9,
		OpenGiftBoxError = 10,
		GachaNumberError = 11,
		AlreadyFetchPregachaError = 12,
		CooldownNotOver = 255
	}
}
