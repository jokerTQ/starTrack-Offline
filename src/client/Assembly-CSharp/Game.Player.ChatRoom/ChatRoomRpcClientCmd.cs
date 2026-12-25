namespace Game.Player.ChatRoom
{
	public enum ChatRoomRpcClientCmd
	{
		sync = 528,
		create = 529,
		apply_private = 530,
		join_public = 531,
		check = 532,
		kick = 533,
		quit = 534,
		disband = 535,
		check_target = 536,
		kick_target = 537,
		disband_target = 544,
		search = 560,
		tag_search = 561,
		members = 562,
		edit = 563,
		apply_msg = 576,
		join_msg = 577,
		kick_msg = 578,
		refuse_msg = 579,
		chat_target = 580,
		private_msg = 768,
		public_msg_list = 769,
		guild_msg = 770,
		raid_msg = 771,
		public_cycled_msg_list = 772,
		error = 65535
	}
}
