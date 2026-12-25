using System;
using System.Collections.Generic;
using Game.Utility;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UITrainingFx : MonoBehaviour
	{
		[SerializeField]
		private UIPlayTween _uiptStartFx;

		[SerializeField]
		private UIPlayTween _uiptSuccessFx;

		[SerializeField]
		private UIPlayTween _uiptFailureFx;

		[SerializeField]
		private ParticleSystem _particle;

		[SerializeField]
		private GameObject _colliderWall;

		[SerializeField]
		private GameObject[] _collisions;

		[SerializeField]
		private GameObject[] _balls;

		[SerializeField]
		private GameObject[] _materials;

		[SerializeField]
		private UIGrid _gridMaterials;

		private bool _inWork;

		private Action _callBack;

		public bool InWork => _inWork;

		private void OnDisable()
		{
			_callBack = null;
		}

		public void PlayFX(bool success, List<int> validIndex, Action callBack)
		{
			if (validIndex == null)
			{
				Log.Warn("Unexpected index data to play, abort");
			}
			_inWork = true;
			_callBack = callBack;
			_colliderWall.SetGoActive(bActive: true);
			for (int i = 0; i < _collisions.Length; i++)
			{
				_balls[i].SetGoActive(validIndex.Contains(i));
				_materials[i].SetGoActive(validIndex.Contains(i));
				_collisions[i].SetGoActive(validIndex.Contains(i));
			}
			_gridMaterials.Reposition();
			GlobalFunc.AddEventDelegate(_uiptStartFx.onFinished, this, "OnStartFxFinish", true, success);
			_uiptStartFx.Play(forward: true);
		}

		private void OnStartFxFinish(bool bSucc)
		{
			if (bSucc)
			{
				PlaySuccess();
			}
			else
			{
				PlayFailure();
			}
		}

		public void ForceSuccess(Action callBack)
		{
			_inWork = true;
			_callBack = callBack;
			if (_colliderWall != null)
			{
				_colliderWall.SetGoActive(bActive: true);
			}
			if (_gridMaterials != null && _gridMaterials.gameObject != null)
			{
				_gridMaterials.Reposition();
			}
			if (_uiptSuccessFx != null && _uiptSuccessFx.gameObject != null)
			{
				_uiptSuccessFx.Play(forward: true);
			}
		}

		public void OnBallFinished()
		{
			if ((bool)_particle)
			{
				_particle.gameObject.SetGoActive(bActive: true);
				_particle.Play();
			}
		}

		public void OnEnd()
		{
			_inWork = false;
			if (_callBack != null)
			{
				_callBack();
			}
			_colliderWall.SetGoActive(bActive: false);
		}

		private void PlaySuccess()
		{
			_uiptSuccessFx.Play(forward: true);
		}

		private void PlayFailure()
		{
			_uiptFailureFx.Play(forward: true);
		}
	}
}
