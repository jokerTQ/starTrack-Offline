namespace Game.Player.Achievement
{
	public enum InitDataFlag
	{
		HasPoint = 1,
		HasAchieved = 2,
		HasReward = 4,
		HasPercentage = 8,
		HasExpiration = 0x10,
		More = 0x20
	}
}
