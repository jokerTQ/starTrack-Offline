namespace Game.Player.Raid
{
	public enum RaidRpcReplyCmd
	{
		sync_roominfo = 512,
		search_room_reply = 528,
		create_room_reply = 529,
		join_room_reply = 530,
		leave_room_reply = 531,
		remove_member_reply = 532,
		modify_room_reply = 533,
		pickup_role_reply = 592,
		ready_start_reply = 593,
		error = 65535
	}
}
