using System;
using Game.Common;
using Game.Res.Common;
using TitanUtil;
using UnityEngine;

namespace Game.Res.Scene
{
	[RequireComponent(typeof(BackgroundConf))]
	public class BackgroundCtrl : MonoBehaviour
	{
		private BackgroundConf _conf;

		private void Awake()
		{
			_conf = base.gameObject.GetComponent<BackgroundConf>();
			_conf.Dispatcher.AddNotExistListener(1, OnConfUpdate);
		}

		private void OnDestroy()
		{
			_conf.Dispatcher.RemoveExistListener(1, OnConfUpdate);
		}

		private void OnConfUpdate(GameConfEvent obj)
		{
			try
			{
				ValidationUtil.ArgumentNotNull(_conf.Camera, "_conf.Camera (line. 26)", string.Empty);
				MeshRenderer componentInChildren = _conf.Camera.gameObject.GetComponentInChildren<MeshRenderer>();
				GameObject gameObject = null;
				if (componentInChildren != null && gameObject != null)
				{
					componentInChildren.gameObject.SetGoActive(bActive: true);
					gameObject.transform.parent = componentInChildren.transform;
					componentInChildren.material = gameObject.GetComponent<MeshRenderer>().material;
					componentInChildren.transform.DestroyChildren();
					return;
				}
				if (componentInChildren != null)
				{
					componentInChildren.gameObject.SetGoActive(bActive: false);
				}
				if (gameObject != null)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
			}
			catch (Exception ex)
			{
				Log.Warn("Background ctrl apply: {0}", ex.Message);
			}
		}
	}
}
