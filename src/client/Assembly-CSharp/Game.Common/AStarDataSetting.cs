using System;

namespace Game.Common
{
	[Serializable]
	public class AStarDataSetting : NodeSetting
	{
		public AStarDataSetting(bool value)
		{
			SetEnable(value);
		}
	}
}
