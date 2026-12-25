using System.Collections.Generic;

namespace Game.Common
{
	public class PathCutterResult
	{
		public IList<Point> path;

		public Point lastPos;

		public bool isFinish;

		public PathCutterResult()
		{
			path = new List<Point>();
			isFinish = true;
		}

		public override string ToString()
		{
			return $"isFinish : {isFinish.ToString()}\nlastPos : {lastPos.ToString()}\npath : {path.ToString()}";
		}
	}
}
