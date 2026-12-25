using System;

namespace Game.Common
{
	public class AStarNode : CommonNodeBase
	{
		private float _costFromStart;

		private float _costToGoal;

		private AStarNode _parent;

		private float _limitRange;

		public float CostFromStart
		{
			get
			{
				return _costFromStart;
			}
			set
			{
				_costFromStart = value;
			}
		}

		public float CostToGoal
		{
			get
			{
				return _costToGoal;
			}
			set
			{
				_costToGoal = value;
			}
		}

		public float TotalCost => (float)Math.Round(CostFromStart + CostToGoal, 8);

		public AStarNode Parent
		{
			get
			{
				return _parent;
			}
			set
			{
				_parent = value;
			}
		}

		public float LimitRange
		{
			get
			{
				return _limitRange;
			}
			set
			{
				_limitRange = value;
			}
		}

		public AStarNode(Point pos)
			: base(pos)
		{
		}

		public AStarNode(int x, int y)
			: base(x, y)
		{
		}
	}
}
