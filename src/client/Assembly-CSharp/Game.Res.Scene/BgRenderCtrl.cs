using System;
using Game.Common;
using Game.Res.Common;
using TitanUtil;
using UnityEngine;

namespace Game.Res.Scene
{
	[RequireComponent(typeof(BgRenderConf))]
	public class BgRenderCtrl : MonoBehaviour
	{
		private BgRenderConf _conf;

		private void Awake()
		{
			_conf = base.gameObject.GetComponent<BgRenderConf>();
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
				_conf.Camera.backgroundColor = _conf.BgColor;
			}
			catch (Exception ex)
			{
				Log.Warn("Bg color render ctrl apply: {0}", ex.Message);
			}
		}
	}
}
