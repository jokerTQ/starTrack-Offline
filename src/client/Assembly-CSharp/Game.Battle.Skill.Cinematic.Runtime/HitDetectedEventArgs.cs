using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Runtime
{
	public sealed class HitDetectedEventArgs
	{
		public Object Hitter { get; set; }

		public Object Hittee { get; set; }
	}
}
