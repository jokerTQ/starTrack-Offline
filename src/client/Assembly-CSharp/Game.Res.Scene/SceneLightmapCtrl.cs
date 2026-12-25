using Game.Res.Common;
using UnityEngine;

namespace Game.Res.Scene
{
	[RequireComponent(typeof(SceneLightmapConf))]
	public sealed class SceneLightmapCtrl : MonoBehaviour
	{
		private SceneLightmapConf _conf;

		private void Awake()
		{
			_conf = base.gameObject.GetComponent<SceneLightmapConf>();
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
			LightmapSettings.lightmapsMode = _conf.Mode;
			LightmapData[] array = new LightmapData[_conf.Textures.Length];
			for (int i = 0; i < _conf.Textures.Length; i++)
			{
				LightmapTexture lightmapTexture = _conf.Textures[i];
				LightmapData lightmapData = new LightmapData();
				lightmapData.lightmapFar = lightmapTexture.Far;
				lightmapData.lightmapNear = lightmapTexture.Near;
				array[i] = lightmapData;
			}
			LightmapSettings.lightmaps = array;
		}
	}
}
