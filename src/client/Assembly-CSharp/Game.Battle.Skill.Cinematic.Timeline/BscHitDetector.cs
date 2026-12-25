using System;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscHitDetector : MonoBehaviour
	{
		public Action<Collider> OnHit { get; set; }

		private void OnTriggerEnter(Collider other)
		{
			if (OnHit != null)
			{
				OnHit(other);
			}
		}
	}
}
