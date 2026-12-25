namespace Game.Player.Orbment
{
	public enum OrbmentRpcClientCmd
	{
		Sync = 512,
		Create = 513,
		Remove = 514,
		InsertQuartz = 528,
		RemoveQuartz = 529,
		UpdateMasterQuartzXp = 530,
		UpgradeQuartz = 531,
		UnlockSlot = 544,
		UpgradeSlot = 545,
		Error = 65535
	}
}
