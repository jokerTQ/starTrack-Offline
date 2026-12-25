using System.Collections.Generic;
using UnityEngine;

namespace Game.Player.Dungeon
{
	public class ReconnectInfo
	{
		public List<string> BattleMob { get; set; }

		public int TransportTargetUid { get; set; }

		public Vector3 LastPosition { get; set; }

		public List<InteractArgument> Interacts { get; set; }

		public ReconnectInfo()
		{
			LastPosition = Vector3.zero;
			Interacts = null;
			BattleMob = new List<string>();
		}
	}
}
