using Game.Core.Extension;
using UnityEngine;

namespace Game.Res.Fx
{
	public class FxRes : MonoBehaviour
	{
		public FxHardpointCtrl HardpointCtrl { get; private set; }

		private void Awake()
		{
			HardpointCtrl = base.gameObject.GetOrAddComponent<FxHardpointCtrl>();
		}
	}
}
