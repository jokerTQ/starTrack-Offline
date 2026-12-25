namespace Game.Player.ChatRoom
{
	public enum ChatRoomRpcServerCmd
	{
		create = 273,
		apply_private = 274,
		join_public = 275,
		check = 276,
		kick = 277,
		quit = 278,
		disband = 279,
		search = 304,
		tag_search = 305,
		members = 306,
		applys = 307,
		edit = 308,
		chat = 324,
		guild_chat = 325,
		raid_chat = 326,
		private_msg_by_name = 336,
		private_msg_by_uid = 337,
		public_msg = 338,
		get_pmsg_list = 339,
		query_player = 340
	}
}
