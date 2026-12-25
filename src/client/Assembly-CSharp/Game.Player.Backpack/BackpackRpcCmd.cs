namespace Game.Player.Backpack
{
	public enum BackpackRpcCmd
	{
		SellReq = 3,
		SellRply = 4,
		DropReq = 23,
		DropRply = 24,
		ExchangeReq = 25,
		ExchangeRply = 26,
		IdentifyReq = 27,
		IdentifyRply = 28,
		BuyCapacityReq = 29,
		BuyCapacityRply = 30,
		WearEquipmentReq = 33,
		WearEquipmentRply = 34,
		UpgradeEquipmentReq = 35,
		UpgradeEquipmentRply = 36,
		BackpackReq = 81,
		BackpackRply = 82,
		StorageBackpackReq = 83,
		StorageBackpackRply = 84,
		UpgradeEnhanceEquipmentReq = 97,
		UpgradeEnhanceEquipmentRply = 98,
		RecreateEquipmentReq = 99,
		RecreateEquipmentRply = 100,
		EnchantReq = 113,
		EnchantRply = 114,
		EnchantTimesReq = 115,
		EnchantTimesRply = 116,
		BackpackChange = 145,
		BackpackExtended = 146,
		TriggerModifyItem = 147,
		Error = 65535
	}
}
