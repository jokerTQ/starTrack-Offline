namespace Dungeon2
{
	public class GateAnimFinishHandler : InteractAnimeHandler
	{
		public override void DoAction(params object[] args)
		{
			SetMovable(args);
		}
	}
}
