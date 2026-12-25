namespace Game.Player.ChatRoom
{
	public static class SpecialMessageDefine
	{
		public const string SPECIAL_KEY = "\a";

		public const int SPECIAL_MSG_ARRAY_MAX_COUNT = 5;

		public const int PLAYER_NAME = 0;

		public const int COMMAND_INDEX = 1;

		public const int SPECIAL_MSG_PARAM_1 = 2;

		public const int SPECIAL_MSG_PARAM_2 = 3;

		public const int MSG_BBCODE_END = 4;

		public const string EMOJI_SPRITE_NAME = "MK_";

		public const int EMOJI_ONE_PAGE_NUM = 18;

		public const int EMOJI_MAX_NUM = 31;

		public static string GetSpecialMsg(ChatMsgType chatMsgType, string param1, string param2)
		{
			if (chatMsgType == ChatMsgType.normal)
			{
				return param1;
			}
			return string.Format("{0}{1}{2}{3}{4}{5}{6}", "\a", (int)chatMsgType, "\a", param1, "\a", param2, "\a");
		}

		public static ChatMsgType GetChatMsgType(string command)
		{
			ChatMsgType result = ChatMsgType.normal;
			for (int i = 0; i < 5; i++)
			{
				if (command == i.ToString())
				{
					result = (ChatMsgType)i;
				}
			}
			return result;
		}

		public static string GetEmojiSpriteName(string specialMsg)
		{
			return string.Format("{0}{1}", "MK_", specialMsg);
		}
	}
}
