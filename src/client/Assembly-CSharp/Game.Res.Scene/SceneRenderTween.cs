using System.Collections.Generic;
using MovementEffects;
using UnityEngine;

namespace Game.Res.Scene
{
	public sealed class SceneRenderTween : MonoBehaviour
	{
		[SerializeField]
		private SceneRenderConf _renderConf;

		public Color fromFogColor;

		public float fromFogDensity;

		public float fromFogStartDistance;

		public float fromFogEndDistance;

		public Color toFogColor;

		public float toFogDensity;

		public float toFogStartDistance;

		public float toFogEndDistance;

		public float duration = 0.5f;

		public AnimationCurve timeCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

		private float _nowTime;

		public void Play(bool forward)
		{
			if (_renderConf != null)
			{
				_nowTime = 0f;
				Timing.RunCoroutine(PlayAnimation(forward));
			}
		}

		private IEnumerator<float> PlayAnimation(bool forward)
		{
			while (AnimationMove(forward))
			{
				yield return Timing.WaitForOneFrame;
			}
		}

		private bool AnimationMove(bool forward)
		{
			_nowTime += Time.deltaTime;
			float t = ((!forward) ? (1f - timeCurve.Evaluate(_nowTime / duration)) : timeCurve.Evaluate(_nowTime / duration));
			_renderConf.FogColor = Color.Lerp(fromFogColor, toFogColor, t);
			_renderConf.FogDensity = Mathf.Lerp(fromFogDensity, toFogDensity, t);
			_renderConf.FogStartDistance = Mathf.Lerp(fromFogStartDistance, toFogStartDistance, t);
			_renderConf.FogEndDistance = Mathf.Lerp(fromFogEndDistance, toFogEndDistance, t);
			_renderConf.SendUpdate();
			if (_nowTime < duration)
			{
				return true;
			}
			return false;
		}
	}
}
