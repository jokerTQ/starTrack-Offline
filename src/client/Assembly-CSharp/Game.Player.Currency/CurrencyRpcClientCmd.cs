namespace Game.Player.Currency
{
	public enum CurrencyRpcClientCmd
	{
		Sync = 512,
		Update = 513,
		Resync = 514,
		Sync_Incentive_Table = 515,
		Sync_Incentive_Record = 516,
		Sync_Charge_Record = 517,
		Sync_Server_Time = 767,
		Error = 65535
	}
}
