using System;
using Game.Common.Curve;
using UnityEngine;

namespace Game.Common.Tween
{
	public static class SimpleTweenerUtil
	{
		public static void TweenPositionTo(GameObject go, Vector3 to, float duration, SimpleEaseCurve.EaseType type = SimpleEaseCurve.EaseType.Linear, Action callback = null)
		{
			if ((bool)go)
			{
				SimplePositionTweener simplePositionTweener = AddTweener<SimplePositionTweener>(go, duration, type);
				simplePositionTweener.To = to;
				simplePositionTweener.CallBack = callback;
				simplePositionTweener.Play();
			}
		}

		public static void TweenRotationTo(GameObject go, Vector3 to, float duration, SimpleEaseCurve.EaseType type = SimpleEaseCurve.EaseType.Linear, Action callback = null)
		{
			if ((bool)go)
			{
				SimpleRotationTweener simpleRotationTweener = AddTweener<SimpleRotationTweener>(go, duration, type);
				simpleRotationTweener.To = to;
				simpleRotationTweener.CallBack = callback;
				simpleRotationTweener.Play();
			}
		}

		public static void TweenScaleTo(GameObject go, Vector3 to, float duration, SimpleEaseCurve.EaseType type = SimpleEaseCurve.EaseType.Linear, Action callback = null)
		{
			if ((bool)go)
			{
				SimpleScaleTweener simpleScaleTweener = AddTweener<SimpleScaleTweener>(go, duration, type);
				simpleScaleTweener.To = to;
				simpleScaleTweener.CallBack = callback;
				simpleScaleTweener.Play();
			}
		}

		public static void TweenAll(params SimpleTweenerBase[] tweeners)
		{
			if (tweeners == null)
			{
				return;
			}
			foreach (SimpleTweenerBase simpleTweenerBase in tweeners)
			{
				if (simpleTweenerBase != null)
				{
					simpleTweenerBase.Play();
				}
			}
		}

		private static T AddTweener<T>(GameObject go, float duration, SimpleEaseCurve.EaseType type) where T : SimpleTweenerBase
		{
			T result = go.AddComponent<T>();
			result.Curve = SimpleEaseCurve.GetCurve(type);
			result.Duration = duration;
			return result;
		}
	}
}
