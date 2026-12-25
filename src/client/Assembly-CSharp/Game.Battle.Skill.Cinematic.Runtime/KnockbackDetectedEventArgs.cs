using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Runtime
{
	public sealed class KnockbackDetectedEventArgs
	{
		public float Duration { get; set; }

		public Object Target { get; set; }
	}
}
