using UnityEngine;

namespace Game.Common.Tween
{
	public class SimpleScaleTweener : SimpleVector3Tweener
	{
		protected override void OnAwake()
		{
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnPlay()
		{
			base.From = base.transform.localScale;
		}

		protected override void OnTween(Vector3 value)
		{
			base.transform.localScale = value;
		}

		protected override void OnTweenFinish()
		{
		}
	}
}
