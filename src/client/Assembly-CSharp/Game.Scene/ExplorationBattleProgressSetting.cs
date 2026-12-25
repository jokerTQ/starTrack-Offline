namespace Game.Scene
{
	public class ExplorationBattleProgressSetting : ExplorationProgressSetting
	{
		public override float PanelProgress => 0.2f;

		public override float District => 0.1f;

		public override float BattlePreLoad => 0.4f;

		public override float BattleInit => 0.25f;

		public override bool WaitBattleSceneLoad => true;
	}
}
