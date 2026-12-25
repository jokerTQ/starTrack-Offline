using UnityEngine;

namespace Game.Common.Cameras
{
	public class MovementRestrictions : MonoBehaviour
	{
		public bool xAxis = true;

		public bool yAxis = true;

		public bool zAxis = true;

		private Transform myTransform;

		[SerializeField]
		private Vector3 _positive;

		[SerializeField]
		private Vector3 _negative;

		private Vector3 curLocalPos = Vector3.zero;

		private Vector3 lastLocalPos = Vector3.zero;

		public Vector3 Positive
		{
			get
			{
				return _positive;
			}
			set
			{
				_positive = value;
				PositiveValue();
			}
		}

		public Vector3 Negative
		{
			get
			{
				return _negative;
			}
			set
			{
				_negative = value;
				NegativeValue();
			}
		}

		private void PositiveValue()
		{
			if (_positive.x < 0f)
			{
				_positive.x = 0f;
			}
			if (_positive.y < 0f)
			{
				_positive.y = 0f;
			}
			if (_positive.z < 0f)
			{
				_positive.z = 0f;
			}
		}

		private void NegativeValue()
		{
			if (_negative.x > 0f)
			{
				_negative.x = 0f;
			}
			if (_negative.y > 0f)
			{
				_negative.y = 0f;
			}
			if (_negative.z > 0f)
			{
				_negative.z = 0f;
			}
		}

		public void Restrictions()
		{
			if (myTransform == null)
			{
				myTransform = base.transform;
			}
			curLocalPos = myTransform.localPosition;
			if (curLocalPos == lastLocalPos)
			{
				return;
			}
			lastLocalPos = curLocalPos;
			if (xAxis)
			{
				if (curLocalPos.x - _positive.x > 0f)
				{
					curLocalPos.x = _positive.x;
				}
				if (curLocalPos.x - _negative.x < 0f)
				{
					curLocalPos.x = _negative.x;
				}
			}
			if (yAxis)
			{
				if (curLocalPos.y - _positive.y > 0f)
				{
					curLocalPos.y = _positive.y;
				}
				if (curLocalPos.y - _negative.y < 0f)
				{
					curLocalPos.y = _negative.y;
				}
			}
			if (zAxis)
			{
				if (curLocalPos.z - _positive.z > 0f)
				{
					curLocalPos.z = _positive.z;
				}
				if (curLocalPos.z - _negative.z < 0f)
				{
					curLocalPos.z = _negative.z;
				}
			}
			myTransform.localPosition = curLocalPos;
		}

		private void Start()
		{
			myTransform = base.transform;
			PositiveValue();
			NegativeValue();
		}

		private void LateUpdate()
		{
			Restrictions();
		}
	}
}
