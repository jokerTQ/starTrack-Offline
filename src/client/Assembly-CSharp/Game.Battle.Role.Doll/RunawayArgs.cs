using System;
using Game.Battle.Skill.Cinematic;
using Game.Common.Role.Doll;

namespace Game.Battle.Role.Doll
{
	public class RunawayArgs : DollBehaviourArgs
	{
		public BscDirector Director;

		public BattleUnit Unit;

		public Action OnPlayEnd;

		public BattleDoll Doll => Unit.Doll;
	}
}
