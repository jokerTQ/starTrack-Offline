namespace Game.Player.Referee
{
	public enum RefereeRpcClientCmd
	{
		sync = 784,
		sync_referral = 785,
		sync_referee = 786,
		invite = 1057,
		accept = 1058,
		reject = 1059,
		target_not_exist = 1060,
		reward = 1296,
		remove_referral = 1297,
		error = 65535
	}
}
