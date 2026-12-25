using System;
using Game.Battle;
using Game.Battle.Role.Doll;
using Game.Battle.Skill.Cinematic;

namespace Game.Common.Role.Doll
{
	public class ChangeArgs : DollBehaviourArgs
	{
		private ChangeData _data;

		public BscDirector Director { get; set; }

		public Action OnPlayEnd { get; set; }

		public BattleDoll Current { get; private set; }

		public BattleDoll Target { get; private set; }

		public ChangeData Data
		{
			get
			{
				return _data;
			}
			set
			{
				_data = value;
				Current = _data.Current.Doll;
				Target = _data.Target.Doll;
			}
		}
	}
}
