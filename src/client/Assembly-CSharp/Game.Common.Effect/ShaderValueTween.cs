using System;
using System.Collections.Generic;
using MovementEffects;
using UnityEngine;

namespace Game.Common.Effect
{
	public class ShaderValueTween : MonoBehaviour
	{
		public UnityEngine.Material material;

		public float length = 0.3f;

		private float _time;

		public bool useColor;

		public string colorValueName = "_Color";

		public Color fromColor = new Color(0f, 0f, 0f, 0f);

		public Color toColor = new Color(1f, 1f, 1f, 1f);

		public bool useFloat;

		public string floatValueName;

		public float fromFloat;

		public float toFloat = 1f;

		public float delayOnAction = 0.3f;

		public Action OnTweenEnd { get; set; }

		private void OnDisable()
		{
			OnTweenEnd = null;
		}

		public void Play(bool forward)
		{
			_time = 0f;
			Timing.RunCoroutine(IETween(forward));
		}

		private IEnumerator<float> IETween(bool forward)
		{
			while (UpdateStatus(forward))
			{
				yield return Timing.WaitForOneFrame;
			}
			if (OnTweenEnd != null)
			{
				OnTweenEnd();
			}
		}

		private bool UpdateStatus(bool forward)
		{
			_time += Time.deltaTime;
			float affect = _time / length;
			UpdateColor(forward, affect);
			UpdateFloat(forward, affect);
			if (_time < length + delayOnAction)
			{
				return true;
			}
			return false;
		}

		private void UpdateColor(bool forward, float affect)
		{
			if (useColor)
			{
				Color color = ((!forward) ? Color.Lerp(fromColor, toColor, 1f - affect) : Color.Lerp(fromColor, toColor, affect));
				material.SetColor(colorValueName, color);
			}
		}

		private void UpdateFloat(bool forward, float affect)
		{
			if (useFloat)
			{
				float value = ((!forward) ? Mathf.Lerp(fromFloat, toFloat, 1f - affect) : Mathf.Lerp(fromFloat, toFloat, affect));
				material.SetFloat(floatValueName, value);
			}
		}
	}
}
