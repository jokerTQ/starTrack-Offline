namespace Game.Player.Battle
{
	public enum BattleRpcServerCmd
	{
		Attack = 101,
		Retreat = 102,
		Spell = 103,
		Move = 104,
		Wait = 105,
		Use = 106,
		EndReward = 107,
		SBreak = 108,
		StartTurn = 109,
		Continue = 110,
		RequestAction = 111,
		SkillPolling = 113,
		OpeningSkill = 114,
		RolesHpRecord = 115,
		ResetCheckpoint = 116,
		StartBattle = 117,
		RaidResume = 118,
		ErrorDataInfo = 999
	}
}
