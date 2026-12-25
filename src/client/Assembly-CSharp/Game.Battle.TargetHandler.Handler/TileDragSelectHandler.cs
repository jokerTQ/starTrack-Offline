using Game.Battle.Map;
using Game.Core.Common.FSM;
using UnityEngine;

namespace Game.Battle.TargetHandler.Handler
{
	public class TileDragSelectHandler : HandlerBase
	{
		public TileDragSelectHandler(StateUserData userData)
			: base(userData)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			MouseDragSelect(request.CurrTile, request.CameraTarget);
		}

		private void MouseDragSelect(MapTile tile, Transform cameraTarget)
		{
			if (_mapManager.CurrDrag != null)
			{
				_mapManager.CurrDrag.CancelSelect();
			}
			_mapManager.CurrDrag = tile;
			_mapManager.CurrDrag.BeSelect();
			_cameraCtrl.Target = cameraTarget;
		}
	}
}
