namespace Game.Player.Arena
{
	public enum ArenaRpcClientCmd
	{
		sync_reply = 784,
		sync_enemy_reply = 785,
		sync_teams_reply = 786,
		ranking_reply = 787,
		record_reply = 788,
		reward_list_reply = 789,
		vs_begin_reply = 790,
		reward_get_reply = 791,
		battle_end = 1040,
		vs_end = 1041,
		arena_energy_less = 1042,
		send_note = 1043,
		arena_bonus = 1044,
		arena_energy_no_more = 1045,
		query_team_reply = 1046,
		error = 65535
	}
}
