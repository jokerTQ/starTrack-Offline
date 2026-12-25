using System;

namespace Game.Player.Role
{
	[Flags]
	public enum RoleConsumeContextFlag
	{
		Any = 0,
		ConsumeOnDisband = 1,
		ConsumeOnAdvance = 2,
		ConsumeOnTrain = 4,
		ConsumeOnInstruct = 8
	}
}
