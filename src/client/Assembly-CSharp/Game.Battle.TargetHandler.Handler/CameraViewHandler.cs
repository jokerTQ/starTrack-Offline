using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class CameraViewHandler : HandlerBase
	{
		public CameraViewHandler(StateUserData userData)
			: base(userData)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			_cameraCtrl.ChangeState(request.EnCamera);
			if (request.CurrTile == null)
			{
				_cameraCtrl.Target = base.NowUnit.Doll.transform;
				_mouseInput.OnMouseStatus(base.NowUnit.Deployment.Center);
			}
			else
			{
				_cameraCtrl.Target = request.CurrTile.transform;
				_mouseInput.OnMouseStatus(request.CurrTile.Data.Point);
			}
		}
	}
}
