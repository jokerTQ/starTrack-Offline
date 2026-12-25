using System.Collections.Generic;
using UnityEngine;

namespace Game.Common
{
	public class SpreadAlgorithm : MapAlgorithmBase
	{
		public enum SpreadType
		{
			SpreadFromCenter,
			SpreadFromBorder
		}

		private delegate List<Point> SpreadMethod(RoleDeployment body, float range);

		private int _nowMark;

		private List<Point> _result;

		private Point _currentStart;

		private bool _fullArea;

		private RoleDeployment _argumentRole;

		private SpreadMethod _spreadMethod;

		public SpreadType UseSpreadMethod
		{
			set
			{
				switch (value)
				{
				case SpreadType.SpreadFromCenter:
					_spreadMethod = SpreadFromCenter;
					break;
				case SpreadType.SpreadFromBorder:
					_spreadMethod = SpreadFromBorder;
					break;
				}
			}
		}

		public SpreadAlgorithm()
			: this(SpreadType.SpreadFromCenter, isFullArea: false)
		{
		}

		public SpreadAlgorithm(SpreadType type, bool isFullArea)
		{
			_fullArea = isFullArea;
			UseSpreadMethod = type;
		}

		public void SetMap(SpreadMap map)
		{
			base.MapObj = map;
		}

		public List<Point> SpreadFromCenter(RoleDeployment body, float range)
		{
			_result = new List<Point>();
			_argumentRole = body;
			_nowMark = Random.Range(int.MinValue, int.MaxValue);
			_currentStart = body.Center;
			DoSpread(_currentStart.x, _currentStart.y, body.Center, range, body);
			return _result;
		}

		public List<Point> SpreadFromBorder(RoleDeployment body, float range)
		{
			_result = new List<Point>();
			_argumentRole = body;
			for (int i = 0; i < body.BodySize; i++)
			{
				_nowMark = Random.Range(int.MinValue, int.MaxValue);
				_currentStart = body.GetBodyLoc(i);
				DoSpread(_currentStart.x, _currentStart.y, body.Center, range, body);
			}
			return _result;
		}

		private void DoSpread(int x, int y, Point from, float range, RoleDeployment body)
		{
			GetEffectArea(x - 1, y - 1, from, range, body);
			GetEffectArea(x, y - 1, from, range, body);
			GetEffectArea(x + 1, y - 1, from, range, body);
			GetEffectArea(x - 1, y, from, range, body);
			GetEffectArea(x + 1, y, from, range, body);
			GetEffectArea(x - 1, y + 1, from, range, body);
			GetEffectArea(x, y + 1, from, range, body);
			GetEffectArea(x + 1, y + 1, from, range, body);
		}

		private bool NotRepeatAdd<T>(List<T> list, T item)
		{
			if (!list.Contains(item))
			{
				list.Add(item);
				return true;
			}
			return false;
		}

		private void GetEffectArea(int x, int y, Point from, float range, RoleDeployment body)
		{
			if (!base.MapObj.IsOverflow(x, y))
			{
				Point point = new Point(x, y);
				SpreadNode spreadNode = (SpreadNode)base.MapObj.NodeMap[x, y];
				if ((_fullArea || BodyMovableCheck(x, y, body)) && !(Point.Distance(spreadNode.Position, _currentStart) > range) && spreadNode.MarkNumber != _nowMark && CanThrough(from, point))
				{
					spreadNode.MarkNumber = _nowMark;
					NotRepeatAdd(_result, spreadNode.Position);
					DoSpread(x, y, point, range, body);
				}
			}
		}

		protected override bool MoveCondition(int x, int y)
		{
			return ((CommonNodeBase)base.MapObj.NodeMap[x, y]).Movable || _fullArea || _argumentRole.IsBody(new Point(x, y));
		}

		public override IList<Point> ComputingStart(IAlgorithmArgument<Point> algorithmArgs, params object[] args)
		{
			AlgorithmArgument algorithmArgument = (AlgorithmArgument)algorithmArgs;
			return _spreadMethod(algorithmArgument.Deployment, algorithmArgument.Range);
		}
	}
}
