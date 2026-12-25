using Game.Common;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Battle.Map.Area
{
	public class MapRectangleArea : MapAreaBase
	{
		public Point Pivot { get; private set; }

		public Point Target { get; private set; }

		public float Length { get; private set; }

		public float Width { get; private set; }

		private Vector2 Forward { get; set; }

		private Vector2 PerpendicularForward { get; set; }

		private float ForwardDistanceThreshold { get; set; }

		private float PerpendicularForwardDistanceThreshold { get; set; }

		public MapRectangleArea(Point pivot, Point target, float length, float width)
		{
			Set(pivot, target, length, width);
		}

		public void Set(Point pivot, Point target, float length, float width)
		{
			Pivot = pivot;
			Target = target;
			Length = length;
			Width = width;
			Forward = new Vector2(target.x - pivot.x, target.y - pivot.y).normalized;
			ForwardDistanceThreshold = length + MapAreaBase.HALF_TILE_SIZE;
			PerpendicularForward = new Vector2(Forward.y, 0f - Forward.x);
			PerpendicularForwardDistanceThreshold = width / 2f + MapAreaBase.HALF_TILE_SIZE;
		}

		public override bool Contains(Point point)
		{
			if (Length <= 0f || Width <= 0f)
			{
				return false;
			}
			if (Forward == Vector2.zero)
			{
				return false;
			}
			Vector2 vector = new Vector2(point.x - Pivot.x, point.y - Pivot.y);
			if (Vector2.Dot(vector, Forward) <= 0f)
			{
				return false;
			}
			Vector2 vector2 = vector.Project(Forward);
			Vector2 vector3 = vector.Project(PerpendicularForward);
			return vector2.magnitude < ForwardDistanceThreshold && vector3.magnitude < PerpendicularForwardDistanceThreshold;
		}
	}
}
