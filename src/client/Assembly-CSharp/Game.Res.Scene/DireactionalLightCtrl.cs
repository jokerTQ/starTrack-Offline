using System;
using Game.Res.Common;
using TitanUtil;
using UnityEngine;

namespace Game.Res.Scene
{
	[RequireComponent(typeof(DirectionalLightConf))]
	public class DireactionalLightCtrl : MonoBehaviour
	{
		private DirectionalLightConf _conf;

		private void Awake()
		{
			_conf = base.gameObject.GetComponent<DirectionalLightConf>();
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
				if (!(_conf.Light == null))
				{
					_conf.Light.color = _conf.LightColor;
					_conf.Light.intensity = _conf.Intensity;
					_conf.Light.transform.rotation = Quaternion.Euler(_conf.Rotation);
				}
			}
			catch (Exception ex)
			{
				Log.Warn("Light color & intensity render ctrl apply: {0}", ex.Message);
			}
		}
	}
}
