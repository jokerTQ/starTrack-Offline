namespace Game.Player.Backpack
{
	public enum BackpackErrno
	{
		Success = 0,
		Unknown = 1,
		UnknowBpType = 10,
		UnknowCbpType = 11,
		UnknowItem = 12,
		EmptySlot = 13,
		ProtectedSlot = 14,
		NoMoreExtendSlot = 19,
		InvalidCarry = 21,
		NoEnoughItem = 23,
		AmountNotPostive = 24,
		ItemNotExist = 25,
		BuyCapacityFail = 26,
		NotAddable = 32,
		NotRemovable = 33,
		AddItemFail = 34,
		RemoveItemFail = 35,
		Transfer_FromStorageToBackpack = 49,
		NoEnoughCurr = 200,
		CurrWithdrawFault = 201,
		OverMaxCurr = 202,
		CurrDepositFault = 203
	}
}
