using System.Collections.Generic;

namespace Game.Common
{
	public class AStarResult
	{
		public bool isFinish;

		public List<Point> path;

		public override string ToString()
		{
			return $"isFinish : {isFinish.ToString()}\npath : {path.ToString()}";
		}
	}
}
