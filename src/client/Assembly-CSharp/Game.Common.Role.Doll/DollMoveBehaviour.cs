using System;
using UnityEngine;

namespace Game.Common.Role.Doll
{
	public abstract class DollMoveBehaviour : DollBehaviour<DollMoveArgs>
	{
		protected bool _isMoving;

		[SerializeField]
		protected float _speed = 5f;

		protected Vector3 LinearV3(Vector3 start, Vector3 end, float speed)
		{
			if (start == end)
			{
				return end;
			}
			if (speed <= 0f)
			{
				return start;
			}
			Vector3 vector = (end - start).normalized * Time.deltaTime * speed;
			float num = (float)Math.Round(Vector3.Distance(end, start), 2);
			float num2 = (float)Math.Round(Vector3.Distance(start, start + vector), 2);
			if (num2 == 0f || num <= num2)
			{
				return end;
			}
			return start + vector;
		}
	}
}
