namespace Game.Battle.Skill.Cinematic.Runtime
{
	public sealed class BscRuntimeFinalState : BscRuntimeState
	{
		public override bool IsPlaying => true;

		public BscRuntimeFinalState(BscRuntimeCore core)
			: base(core)
		{
		}

		public override void Tick()
		{
			Stop();
		}
	}
}
