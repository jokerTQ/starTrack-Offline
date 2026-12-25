namespace Game.Player.Exploration
{
	public enum ExplorationRpcServerCmd
	{
		Sync = 16,
		DistrictEventCheck = 32,
		SwitchCity = 48,
		SwitchDungeno = 64,
		SwitchBattle = 80,
		UpdateLocation = 96,
		SwitchMap = 112,
		WorldEventCheck = 128,
		Reconnected = 144
	}
}
