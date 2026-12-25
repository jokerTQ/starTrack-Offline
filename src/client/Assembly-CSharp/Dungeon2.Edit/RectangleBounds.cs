using System;
using System.Collections.Generic;
using Game.Common;

namespace Dungeon2.Edit
{
	public class RectangleBounds
	{
		private List<Point> _pointInBounds;

		private Point _origin;

		public int LimitSize { get; private set; }

		public int Right { get; private set; }

		public int Left { get; private set; }

		public int Top { get; private set; }

		public int Bottom { get; private set; }

		public int Width => Right - Left + 1;

		public int Height => Top - Bottom + 1;

		public RectangleBounds(int limitSize)
			: this(limitSize, new Point())
		{
		}

		public RectangleBounds(int limitSize, Point origin)
		{
			LimitSize = limitSize;
			_pointInBounds = new List<Point>();
			_origin = origin;
			ResetBounds();
		}

		public bool IsOverLimitSize(Point pos)
		{
			return PreviewHeight(pos) > LimitSize || PreviewWidth(pos) > LimitSize;
		}

		public void AddPoint(Point pos)
		{
			_pointInBounds.Add(pos);
			RefreshBounds(pos);
		}

		public void RemovePoint(Point pos)
		{
			_pointInBounds.Remove(pos);
			RefreshBounds();
		}

		private void ResetBounds()
		{
			Right = _origin.x;
			Left = _origin.x;
			Top = _origin.y;
			Bottom = _origin.y;
		}

		private void RefreshBounds()
		{
			ResetBounds();
			for (int i = 0; i < _pointInBounds.Count; i++)
			{
				RefreshBounds(_pointInBounds[i]);
			}
		}

		private void RefreshBounds(Point pos)
		{
			Right = Math.Max(Right, pos.x);
			Left = Math.Min(Left, pos.x);
			Top = Math.Max(Top, pos.y);
			Bottom = Math.Min(Bottom, pos.y);
		}

		private int PreviewWidth(Point pos)
		{
			int num = Math.Max(Right, pos.x);
			int num2 = Math.Min(Left, pos.x);
			return num - num2 + 1;
		}

		private int PreviewHeight(Point pos)
		{
			int num = Math.Max(Top, pos.y);
			int num2 = Math.Min(Bottom, pos.y);
			return num - num2 + 1;
		}
	}
}
