using Game.Core.Extension;
using Game.Res.Common;
using UnityEngine;

namespace Game.Res.Scene
{
	[RequireComponent(typeof(SceneRenderCtrl), typeof(SceneLightmapCtrl), typeof(SceneHardpointCtrl))]
	public class SceneRes : BaseGameConfHandler
	{
		public SceneHardpointCtrl HardpointCtrl { get; private set; }

		public SceneLightmapCtrl LightmapCtrl { get; private set; }

		public SceneRenderCtrl RenderCtrl { get; private set; }

		private void Awake()
		{
			HardpointCtrl = base.gameObject.GetOrAddComponent<SceneHardpointCtrl>();
			LightmapCtrl = base.gameObject.GetOrAddComponent<SceneLightmapCtrl>();
			RenderCtrl = base.gameObject.GetOrAddComponent<SceneRenderCtrl>();
		}
	}
}
