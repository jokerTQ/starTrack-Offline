using System.Collections.Generic;

namespace Game.Common
{
	public abstract class MapAlgorithmBase : IAlgorithm<Point>
	{
		public CommonMapBase MapObj { get; set; }

		public bool BevelThrough { get; set; }

		public MapAlgorithmBase()
		{
		}

		protected bool BodyMovableCheck(int x, int y, RoleDeployment role)
		{
			bool flag = true;
			Point[] localLoctions = role.LocalLoctions;
			for (int i = 0; i < role.BodySize; i++)
			{
				int x2 = x + localLoctions[i].x;
				int y2 = y + localLoctions[i].y;
				if (MapObj.IsOverflow(x2, y2))
				{
					flag = false;
					break;
				}
				if (!MoveCondition(x2, y2))
				{
					flag = role.IsBody(new Point(x2, y2));
					if (!flag)
					{
						break;
					}
				}
			}
			return flag;
		}

		public bool CanThrough(Point from, Point to)
		{
			return BevelThrough || MoveCondition(from.x, to.y) || MoveCondition(to.x, from.y);
		}

		protected abstract bool MoveCondition(int x, int y);

		public abstract IList<Point> ComputingStart(IAlgorithmArgument<Point> deployment, params object[] args);

		public void SetMap(MapBase mapModule)
		{
			MapObj = (CommonMapBase)mapModule;
		}
	}
}
