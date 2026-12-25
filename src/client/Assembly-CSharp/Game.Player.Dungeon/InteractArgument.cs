using System;
using System.Collections.Generic;

namespace Game.Player.Dungeon
{
	[Serializable]
	public class InteractArgument
	{
		public string Uid { get; private set; }

		public int UnitType { get; private set; }

		public bool IsLcok { get; private set; }

		public bool Status { get; private set; }

		public InteractArgument(int uid, int unitType, bool isLock, bool status)
		{
			Uid = uid.ToString();
			UnitType = unitType;
			IsLcok = isLock;
			Status = status;
		}

		public InteractArgument(IList<int> args)
		{
			Uid = args[0].ToString();
			UnitType = args[1];
			IsLcok = args[2] == 1;
			Status = args[3] == 1;
		}
	}
}
