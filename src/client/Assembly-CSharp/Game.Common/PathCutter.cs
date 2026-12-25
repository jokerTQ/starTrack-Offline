using System.Collections.Generic;

namespace Game.Common
{
	public static class PathCutter
	{
		public static PathCutterResult CutPath(AStarResult data, float limitRange)
		{
			PathCutterResult pathCutterResult = CutPath(data.path, limitRange);
			pathCutterResult.isFinish &= data.isFinish;
			return pathCutterResult;
		}

		public static PathCutterResult CutPath(IList<Point> path, float limitRange)
		{
			limitRange = MapUtil.NormalizeMoveRange(limitRange);
			PathCutterResult pathCutterResult = new PathCutterResult();
			for (int i = 0; i < path.Count; i++)
			{
				if ((float)MapUtil.NormalizeFloatingPoint(Point.Distance(path[0], path[i])) > limitRange)
				{
					pathCutterResult.isFinish = false;
					break;
				}
				pathCutterResult.path.Add(path[i]);
				pathCutterResult.lastPos = path[i];
			}
			return pathCutterResult;
		}
	}
}
