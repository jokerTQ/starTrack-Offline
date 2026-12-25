using Game.Player.Dungeon;

namespace Game.Dungeon.BreakBox
{
	public interface IBreakBoxRequestHandler
	{
		void ExecuteRequest(BreakBoxRequest request);

		int GetFxId();
	}
}
