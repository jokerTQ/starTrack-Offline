namespace Game.Player.Quest
{
	public enum QuestRpcClientCmd
	{
		Sync = 512,
		Start = 513,
		Complete = 514,
		Fail = 515,
		Abort = 516,
		Reset = 517,
		StartStep = 528,
		UpdateStep = 529,
		CompleteStep = 530,
		Date = 544,
		Nodate = 545,
		Error = 65535
	}
}
