using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2
{
	public class BresenhamVisionValidator : IVisionValidator
	{
		private BresenhamLineAlogrithm _bresenham;

		private IVisionHolder _nodeHolder;

		private int _worldSize;

		private Vector3 _tempVect = Vector3.zero;

		public BresenhamVisionValidator(IVisionHolder holder)
		{
			_nodeHolder = holder;
			_bresenham = new BresenhamLineAlogrithm();
			_worldSize = _nodeHolder.GetMaxSize();
		}

		public bool Valid(INode start, INode end)
		{
			if (_bresenham == null || start == null || end == null)
			{
				return false;
			}
			List<BresenhamData> line = _bresenham.GetLine(start.X, start.Y, end.X, end.Y);
			bool result = true;
			for (int i = 0; i < line.Count; i++)
			{
				int x = line[i].x;
				int y = line[i].y;
				if (x >= 0 && y >= 0 && x < _worldSize && y < _worldSize)
				{
					_tempVect.x = x;
					_tempVect.z = y;
					if (!_nodeHolder.IsTargetValid(_tempVect))
					{
						result = false;
						break;
					}
				}
			}
			return result;
		}
	}
}
