using System;
using UnityEngine;

namespace Game.Common
{
	public class TweenReplayer : MonoBehaviour
	{
		[SerializeField]
		public UITweener[] tweeners;

		[SerializeField]
		public float time = -1f;

		private float _replayTime;

		private void OnEnable()
		{
			if (tweeners == null)
			{
				base.enabled = false;
				return;
			}
			SortTweeners();
			for (int i = 0; i < tweeners.Length; i++)
			{
				if (tweeners[i] != null)
				{
					tweeners[i].ResetToBeginning();
					tweeners[i].PlayForward();
				}
			}
			_replayTime = Time.time + time;
		}

		private void Update()
		{
			if (Time.time > _replayTime && time > 0f)
			{
				base.gameObject.SetGoActive(bActive: false);
			}
		}

		private void Reset()
		{
			tweeners = base.gameObject.GetComponentsInChildren<UITweener>();
			SortTweeners();
		}

		private void SortTweeners()
		{
			Array.Sort(tweeners, delegate(UITweener x, UITweener y)
			{
				if (x.delay > y.delay)
				{
					return -1;
				}
				return (x.delay < y.delay) ? 1 : 0;
			});
		}
	}
}
