namespace Game.Player.Status
{
	public enum StatusRpcClientCmd
	{
		Sync = 512,
		Append = 513,
		Remove = 514,
		Tick = 515,
		Event = 516,
		Clear = 517,
		Refresh = 518,
		Reset = 528,
		Error = 65535
	}
}
