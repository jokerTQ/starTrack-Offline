using Game.Common;
using TitanUtil;

namespace Game.Player.Level
{
	public class LevelUtil
	{
		private class LevelSprite
		{
			public const int Player = 97;

			public const int Bracer = 97;

			public const int Role = 97;

			public const int RoleRelation = 97;
		}

		public static string GetLevelName(LevelType type)
		{
			switch (type)
			{
			case LevelType.Player:
				return CommonUtil.GetText(19977);
			case LevelType.Bracer:
				return CommonUtil.GetText(19978);
			case LevelType.Role:
				Log.Warn("The name of level type {0} is not exist currently", type);
				return string.Empty;
			case LevelType.RoleRelation:
				Log.Warn("The name of level type {0} is not exist currently", type);
				return string.Empty;
			default:
				Log.Warn("Invalid level type {0}", type);
				return string.Empty;
			}
		}

		public static int GetLevelSpriteID(LevelType type)
		{
			switch (type)
			{
			case LevelType.Player:
				return 97;
			case LevelType.Bracer:
				return 97;
			case LevelType.Role:
				return 97;
			case LevelType.RoleRelation:
				return 97;
			default:
				Log.Warn("Invalid level type {0}", type);
				return 0;
			}
		}
	}
}
