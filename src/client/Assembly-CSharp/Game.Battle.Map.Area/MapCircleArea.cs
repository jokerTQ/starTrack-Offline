using Game.Common;
using UnityEngine;

namespace Game.Battle.Map.Area
{
	public class MapCircleArea : MapAreaBase
	{
		public Point Center { get; private set; }

		public float Radius { get; private set; }

		private float DistanceThreshold { get; set; }

		public MapCircleArea(Point center, float radius)
		{
			Set(center, radius);
		}

		public void Set(Point center, float radius)
		{
			Center = center;
			Radius = radius;
			DistanceThreshold = Radius + MapAreaBase.HALF_TILE_SIZE;
		}

		public override bool Contains(Point point)
		{
			if (Radius <= 0f)
			{
				return false;
			}
			return new Vector2(point.x - Center.x, point.y - Center.y).magnitude < DistanceThreshold;
		}
	}
}
