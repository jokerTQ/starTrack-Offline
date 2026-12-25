using Game.Player.Level;

namespace Game.Player.Trigger.Action
{
	public sealed class ModifyLevelLvAction : ITriggerAction
	{
		public LevelType Type { get; set; }

		public int Val { get; set; }

		public int GetActionId()
		{
			return 8194;
		}
	}
}
