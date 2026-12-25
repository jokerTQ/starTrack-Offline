namespace Game.Scene
{
	public class ExplorationProgressSetting
	{
		public virtual float PanelProgress => 0.6f;

		public virtual float District => 0.3f;

		public virtual float BattlePreLoad => 0f;

		public virtual float BattleInit => 0f;

		public virtual float BattleCharPreLoad => 0.05f;

		public virtual bool WaitBattleSceneLoad => false;
	}
}
