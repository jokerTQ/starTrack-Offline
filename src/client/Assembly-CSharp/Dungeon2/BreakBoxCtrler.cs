using Game.Dungeon.BreakBox;
using Game.Player.Dungeon;

namespace Dungeon2
{
	public class BreakBoxCtrler
	{
		private BreakBoxHandleFactory _requestHandleFactory = new BreakBoxHandleFactory();

		public void OnInteractStartFx(DungeonInteract interact, BreakBoxRequest request)
		{
			IBreakBoxRequestHandler handler = _requestHandleFactory.GetHandler(request.type);
			interact.PlayFX(handler.GetFxId());
		}

		public void OnInteractAnimeFinish(BreakBoxRequest request)
		{
			IBreakBoxRequestHandler handler = _requestHandleFactory.GetHandler(request.type);
			handler.ExecuteRequest(request);
		}
	}
}
