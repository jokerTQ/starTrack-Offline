using System.Collections.Generic;

namespace Game.Player.Level
{
	public class LeveUpProcessData
	{
		public Level finalLevel = new Level();

		public Dictionary<int, float> process = new Dictionary<int, float>();

		public float totalIncreaseRate;
	}
}
