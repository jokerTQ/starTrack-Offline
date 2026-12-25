using Game.Common.Cameras;
using UnityEngine;

namespace Dungeon2
{
	public class DungeonCameraCtrl : CameraBase<EnDCState, DunCameraState>
	{
		protected override void OnAwake()
		{
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnLateUpdate()
		{
		}

		public void SetTarget(GameObject go)
		{
			base.Target = go.transform;
		}
	}
}
