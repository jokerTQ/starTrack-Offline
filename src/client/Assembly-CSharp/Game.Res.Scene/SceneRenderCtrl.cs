using Game.Res.Common;
using UnityEngine;

namespace Game.Res.Scene
{
	[RequireComponent(typeof(SceneRenderConf))]
	public sealed class SceneRenderCtrl : MonoBehaviour
	{
		private SceneRenderConf _conf;

		private void Awake()
		{
			_conf = base.gameObject.GetComponent<SceneRenderConf>();
			_conf.Dispatcher.AddNotExistListener(1, OnConfUpdate);
		}

		private void OnDestroy()
		{
			_conf.Dispatcher.RemoveExistListener(1, OnConfUpdate);
		}

		private void OnConfUpdate(GameConfEvent obj)
		{
			Apply();
		}

		private void Apply()
		{
			RenderSettings.fog = _conf.Fog;
			RenderSettings.fogColor = _conf.FogColor;
			RenderSettings.fogMode = _conf.FogMode;
			RenderSettings.fogDensity = _conf.FogDensity;
			RenderSettings.fogStartDistance = _conf.FogStartDistance;
			RenderSettings.fogEndDistance = _conf.FogEndDistance;
		}
	}
}
