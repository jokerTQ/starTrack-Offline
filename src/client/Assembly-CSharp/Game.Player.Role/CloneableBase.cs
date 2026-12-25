using System;

namespace Game.Player.Role
{
	public abstract class CloneableBase : ICloneable
	{
		public object Clone()
		{
			return Utility.CloneObject(this);
		}
	}
}
