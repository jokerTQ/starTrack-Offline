using UnityEngine;

namespace Game.Common.Tween
{
	public class SimplePositionTweener : SimpleVector3Tweener
	{
		[SerializeField]
		private bool worldSpace = true;

		private Vector3 Position
		{
			get
			{
				return (!worldSpace) ? base.transform.localPosition : base.transform.position;
			}
			set
			{
				if (worldSpace)
				{
					base.transform.position = value;
				}
				else
				{
					base.transform.localPosition = value;
				}
			}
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
			base.From = Position;
		}

		protected override void OnTween(Vector3 value)
		{
			Position = value;
		}

		protected override void OnTweenFinish()
		{
		}
	}
}
