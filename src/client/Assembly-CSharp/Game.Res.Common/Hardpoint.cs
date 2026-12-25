using System;
using UnityEngine;

namespace Game.Res.Common
{
	[Serializable]
	public sealed class Hardpoint
	{
		[SerializeField]
		private Transform _hp;

		[SerializeField]
		private Vector3 _angleToCalibrate;

		public Transform Hp => _hp;

		public Vector3 AngleToCalibrate => _angleToCalibrate;

		public Hardpoint(Transform transform)
		{
			_hp = transform;
			_angleToCalibrate = Vector3.zero;
		}

		public Hardpoint(Transform transform, Vector3 angleToCalibrate)
		{
			_hp = transform;
			_angleToCalibrate = angleToCalibrate;
		}
	}
}
