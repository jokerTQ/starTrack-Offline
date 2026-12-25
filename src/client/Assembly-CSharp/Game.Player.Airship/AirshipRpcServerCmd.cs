namespace Game.Player.Airship
{
	public enum AirshipRpcServerCmd
	{
		Sync = 16,
		Check = 32,
		MoveCabinToStorage = 48,
		MoveCabinToShip = 64,
		BuyCabin = 80,
		SaleCabin = 96,
		UnlockCabin = 112,
		AddCabinCrew = 128,
		RemoveCabinCrew = 144,
		UnlockCabinTech = 256,
		UpgradeCabin = 272,
		UpgradeShip = 288,
		StartProduce = 304,
		HarvestProduct = 320,
		SkipProduct = 336,
		CheckProductDone = 352,
		CancelProduct = 368,
		StartBacking = 384,
		QuickProduce = 400,
		CheckBacking = 512,
		CancelBacking = 528,
		AddMultipleCrew = 544,
		HarvestAllProduct = 560,
		AddCabinTime = 576
	}
}
