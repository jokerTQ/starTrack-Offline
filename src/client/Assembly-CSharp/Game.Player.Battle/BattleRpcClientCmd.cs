namespace Game.Player.Battle
{
	public enum BattleRpcClientCmd
	{
		StartBattle = 201,
		EndBattle = 202,
		Attack = 203,
		Retreat = 204,
		Spell = 205,
		Move = 206,
		Wait = 207,
		Use = 208,
		EndReward = 209,
		SBreak = 210,
		StartTurn = 211,
		Continue = 212,
		RoleStatusFlag = 213,
		Resume = 214,
		Retarget = 215,
		Roles = 216,
		SingleRetreat = 217,
		OpeningSkill = 218,
		SkillTarryChange = 219,
		SpellingTarryChange = 220,
		RetreatRateChange = 221,
		Change = 222,
		ItemRange = 223,
		AttrUpdate = 224,
		SkillPolling = 225,
		EndTurn = 226,
		TotalDamage = 227,
		ResetCheckpoint = 228,
		ShowLoading = 229,
		RequestAction = 230,
		Error = 9999
	}
}
