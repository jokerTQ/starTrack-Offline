namespace Game.Player.Upgrade
{
	public enum UpgradeRpcErrno
	{
		Success,
		Failure,
		NotEnoughCurrency,
		NotEnoughItems,
		WithdrawError,
		RemoveItemError,
		ConditionLevelFail,
		ConditionQuestFail,
		ConditionPlayerLevelFail,
		MaxRankReached,
		RoleRarityFail
	}
}
