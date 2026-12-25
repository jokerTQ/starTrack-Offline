using Game.Core.Extension;
using UnityEngine;

namespace Game.Res.Camera
{
	public class CameraRes : MonoBehaviour
	{
		public CameraHardpointCtrl HardpointCtrl { get; private set; }

		private void Awake()
		{
			HardpointCtrl = base.gameObject.GetOrAddComponent<CameraHardpointCtrl>();
		}
	}
}
