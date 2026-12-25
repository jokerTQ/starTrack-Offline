using System;
using Game.Common;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class PlatformTool : MonoBehaviour
	{
		[SerializeField]
		private PlatformsType _type = PlatformsType.Psv;

		[SerializeField]
		private GameObject _target;

		private bool Active => _type == PlatformDefine.Type;

		private void OnEnable()
		{
			SetTargetActive(Active);
		}

		private void OnDisable()
		{
			SetTargetActive(Active);
		}

		private void SetTargetActive(bool isEnable)
		{
			try
			{
				if (Active)
				{
					_target.SetGoActive(isEnable);
				}
			}
			catch (Exception ex)
			{
				Log.Error("Exception error: gameobject name:['{0}'], Message:{1}", base.gameObject.name, ex.Message);
			}
		}
	}
}
