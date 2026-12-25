namespace Game.Player.Role
{
	public enum RoleRpcClientCmd
	{
		SyncData = 513,
		EditTeam = 514,
		OnOffShip = 515,
		SetLocked = 516,
		TrainRole = 517,
		AdvanceRole = 518,
		SelectTeam = 519,
		Expand = 520,
		Disband = 521,
		TeamDeployment = 522,
		UpgradeRelation = 523,
		ModifyKizunaMember = 524,
		AdditionalNumber = 527,
		AvatarChanging = 528,
		get_records_reply = 529,
		PowerUpInherit = 530,
		SyncRole = 561,
		RemoveRole = 562,
		LvChange = 563,
		ChangeBehavior = 564,
		SyncCraft = 565,
		ReturnRole = 566,
		Error = 65535
	}
}
