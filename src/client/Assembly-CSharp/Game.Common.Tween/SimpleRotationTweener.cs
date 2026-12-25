using UnityEngine;

namespace Game.Common.Tween
{
	public class SimpleRotationTweener : SimpleVector3Tweener
	{
		public void SetTo(Quaternion to)
		{
			base.To = to.eulerAngles;
		}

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
			base.From = base.transform.rotation.eulerAngles;
		}

		protected override void OnTween(Vector3 value)
		{
			base.transform.rotation = Quaternion.Euler(value);
		}

		protected override void OnTweenFinish()
		{
		}
	}
}
