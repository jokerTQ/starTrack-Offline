using UnityEngine;

namespace Game.Common.Tween
{
	public abstract class SimpleVector3Tweener : SimpleTweenerBase
	{
		[SerializeField]
		private Vector3 _from;

		[SerializeField]
		private Vector3 _to;

		protected Vector3 Gap => _to - _from;

		public Vector3 From
		{
			get
			{
				return _from;
			}
			protected set
			{
				_from = value;
			}
		}

		public Vector3 To
		{
			get
			{
				return _to;
			}
			set
			{
				_to = value;
			}
		}

		protected sealed override void OnTween(float amount)
		{
			OnTween(From + Gap * amount);
		}

		protected abstract void OnTween(Vector3 value);
	}
}
