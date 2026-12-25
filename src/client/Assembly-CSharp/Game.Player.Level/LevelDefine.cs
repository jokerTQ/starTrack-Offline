using System.Collections.Generic;

namespace Game.Player.Level
{
	public static class LevelDefine
	{
		private static readonly Dictionary<LevelType, LevelSetting> _LEVEL_SETTING = new Dictionary<LevelType, LevelSetting>(LevelTypeComparer.CommInst)
		{
			{
				LevelType.Player,
				new LevelSetting
				{
					unique = true,
					uid = "d1e613d6-ae76-4002-8429-f3c188a936a8"
				}
			},
			{
				LevelType.Bracer,
				new LevelSetting
				{
					unique = true,
					uid = "7a7bad35-be9d-4980-b98b-77779d83cd94"
				}
			},
			{
				LevelType.Role,
				new LevelSetting()
			},
			{
				LevelType.RoleRelation,
				new LevelSetting()
			}
		};

		public static LevelSetting GetLevelSetting(LevelType type)
		{
			return (!_LEVEL_SETTING.ContainsKey(type)) ? new LevelSetting() : _LEVEL_SETTING[type];
		}
	}
}
