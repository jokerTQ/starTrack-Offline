namespace Game.Player.Airship
{
	public enum AirshipRpcClientCmd
	{
		Sync = 1,
		Check = 2,
		BuyCabin = 3,
		SaleCabin = 4,
		MoveCabinToSotrage = 5,
		MoveCabinToShip = 6,
		UnlockCabin = 7,
		AddCabinCrew = 8,
		RemoveCabinCrew = 9,
		UnlockCabinTech = 16,
		OnCrewRemoved = 17,
		UpgradeCabin = 18,
		UpgradeShip = 19,
		StartProduce = 20,
		HarvestProduct = 21,
		SkipProduct = 22,
		CheckProductDone = 23,
		CancelProduct = 24,
		StartBacking = 25,
		QuickProduct = 32,
		ChackBacking = 33,
		ModifyShipLevel = 34,
		CancelBacking = 35,
		AddMultipleCrew = 36,
		HarvestAllProduct = 37,
		AddCabinTime = 38,
		Error = 65535
	}
}
