using System.Collections.Generic;
using Game.Common;
using Game.Common.Map;
using UnityEngine;

namespace Game.Battle.Map
{
	public class BattleMovableCtrl : MapMovableCtrl
	{
		private class MovableInfo
		{
			public RoleDeployment deployment;

			public float moveRange;

			public Dictionary<string, MovablePoint> visitedPoints;
		}

		private class MovablePoint
		{
			public Point point;

			public int iteration;
		}

		private class MovableCandidate
		{
			public Point point;

			public float distanceToDst;

			public float distanceFromSrc;

			public int iterationFromSrc;
		}

		private class AttackableCandidate
		{
			public Point point;

			public float distanceFromSrc;

			public int iterationFromSrc;
		}

		private float _tempMoveRange;

		private AStarAlgorithm AStar => (AStarAlgorithm)_computeTool.GetAlgorithmModule();

		private MapBase MapObj => AStar.MapObj;

		public BattleMovableCtrl(Point mapSize, MapData[,] datas)
			: base(mapSize, datas)
		{
			_computeTool.SetToolModule(AlgorithmKind.AStarNearGoal);
		}

		public AStarResult GetMovePath2(RoleDeployment deployment, Point target, float moveRange)
		{
			_tempMoveRange = moveRange;
			AStar.CustomTraverseCostEstimator = OnTraverseDone;
			return AStar.PathFinding2(deployment, target);
		}

		private float OnTraverseDone(RoleDeployment start, RoleDeployment goal, Point from, Point to)
		{
			if (Point.Distance(start.Center, to) <= _tempMoveRange)
			{
				return 1f;
			}
			return 1 * Mathf.Max(MapObj.Height, MapObj.Width);
		}

		public AStarResult GetAttackPath2(RoleDeployment deployment, Point target, float attackRange, float moveRange)
		{
			return GetAttackPath2(deployment, new RoleDeployment(EnDeploymentSize.One)
			{
				Center = target
			}, attackRange, moveRange);
		}

		public AStarResult GetAttackPath2(RoleDeployment deployment, RoleDeployment target, float attackRange, float moveRange)
		{
			if (IsAttackable(deployment, target, attackRange))
			{
				AStarResult aStarResult = new AStarResult();
				aStarResult.path = new List<Point> { deployment.Center };
				aStarResult.isFinish = true;
				return aStarResult;
			}
			Dictionary<string, MovablePoint> movablePoints = GetMovablePoints(deployment, moveRange);
			Point point = GetNearestAttackablePoint(deployment, target, attackRange, movablePoints);
			bool flag = true;
			if (point == null)
			{
				point = GetNearestMovablePoint(deployment, target, movablePoints);
				flag = false;
			}
			AStarResult movePath = GetMovePath2(deployment, point, moveRange);
			movePath.isFinish = movePath.isFinish && flag;
			return movePath;
		}

		private bool CompareCoord(Point p1, Point p2)
		{
			return (p1.x != p2.x) ? (p1.x < p2.x) : (p1.y < p2.y);
		}

		private bool IsMovable(MovableInfo info, Point from, Point to)
		{
			if (Point.Distance(info.deployment.Center, to) > info.moveRange)
			{
				return false;
			}
			for (int i = 0; i < info.deployment.LocalLoctions.Length; i++)
			{
				Point point = info.deployment.LocalLoctions[i];
				Point point2 = new Point(to.x + point.x, to.y + point.y);
				if (MapObj.IsOverflow(point2.x, point2.y))
				{
					return false;
				}
				if (!info.deployment.IsBody(point2) && !((CommonNodeBase)MapObj.NodeMap[point2.x, point2.y]).Movable)
				{
					return false;
				}
			}
			Point point3 = new Point(from.x, to.y);
			Point point4 = new Point(to.x, from.y);
			bool flag = info.deployment.IsBody(point3) || ((CommonNodeBase)MapObj.NodeMap[point3.x, point3.y]).Movable;
			bool flag2 = info.deployment.IsBody(point4) || ((CommonNodeBase)MapObj.NodeMap[point4.x, point4.y]).Movable;
			return flag || flag2;
		}

		private bool IsAttackable(RoleDeployment deployment, RoleDeployment target, float attackRange)
		{
			float distance = RoleDeployment.GetDistance(deployment, target);
			return distance <= attackRange;
		}

		private bool IsNearerPoint(Point p1, float d1, Point p2, float d2)
		{
			if (d1 == d2 && p1 != null && p2 != null)
			{
				return (p2.x != p1.x) ? (p2.x < p1.x) : (p2.y < p1.y);
			}
			return d1 < d2;
		}

		private bool IsNearerMovablePoint(MovableCandidate c1, MovableCandidate c2)
		{
			if (c1.distanceToDst == c2.distanceToDst)
			{
				if (c1.iterationFromSrc == c2.iterationFromSrc)
				{
					if (c1.distanceFromSrc == c2.distanceFromSrc)
					{
						return CompareCoord(c1.point, c2.point);
					}
					return c1.distanceFromSrc < c2.distanceFromSrc;
				}
				return c1.iterationFromSrc < c2.iterationFromSrc;
			}
			return c1.distanceToDst < c2.distanceToDst;
		}

		private bool IsNearerAttackablePoint(AttackableCandidate c1, AttackableCandidate c2)
		{
			if (c1.iterationFromSrc == c2.iterationFromSrc)
			{
				if (c1.distanceFromSrc == c2.distanceFromSrc)
				{
					return CompareCoord(c1.point, c2.point);
				}
				return c1.distanceFromSrc < c2.distanceFromSrc;
			}
			return c1.iterationFromSrc < c2.iterationFromSrc;
		}

		private List<Point> GetAdjacentPoints(Point p)
		{
			List<Point> list = new List<Point>();
			list.Add(new Point(p.x - 1, p.y - 1));
			list.Add(new Point(p.x - 1, p.y));
			list.Add(new Point(p.x - 1, p.y + 1));
			list.Add(new Point(p.x, p.y - 1));
			list.Add(new Point(p.x, p.y + 1));
			list.Add(new Point(p.x + 1, p.y - 1));
			list.Add(new Point(p.x + 1, p.y));
			list.Add(new Point(p.x + 1, p.y + 1));
			return list;
		}

		private Dictionary<string, MovablePoint> GetMovablePoints(RoleDeployment deployment, float moveRange)
		{
			MovableInfo movableInfo = new MovableInfo();
			movableInfo.deployment = deployment;
			movableInfo.moveRange = moveRange;
			movableInfo.visitedPoints = new Dictionary<string, MovablePoint>();
			GetMovablePoints(movableInfo, deployment.Center);
			return movableInfo.visitedPoints;
		}

		private void GetMovablePoints(MovableInfo info, Point root)
		{
			string key = root.ToString();
			info.visitedPoints[key] = new MovablePoint
			{
				point = root
			};
			Queue<Point> queue = new Queue<Point>();
			queue.Enqueue(root);
			while (queue.Count > 0)
			{
				Point point = queue.Dequeue();
				key = point.ToString();
				int iteration = info.visitedPoints[key].iteration;
				List<Point> adjacentPoints = GetAdjacentPoints(point);
				for (int i = 0; i < adjacentPoints.Count; i++)
				{
					Point point2 = adjacentPoints[i];
					key = point2.ToString();
					if (!info.visitedPoints.ContainsKey(key) && IsMovable(info, point, point2))
					{
						info.visitedPoints[key] = new MovablePoint
						{
							point = point2,
							iteration = iteration + 1
						};
						queue.Enqueue(point2);
					}
				}
			}
		}

		private Point GetNearestMovablePoint(RoleDeployment deployment, RoleDeployment target, Dictionary<string, MovablePoint> movablePoints)
		{
			MovableCandidate movableCandidate = new MovableCandidate();
			movableCandidate.distanceToDst = float.MaxValue;
			movableCandidate.distanceFromSrc = float.MaxValue;
			movableCandidate.iterationFromSrc = int.MaxValue;
			MovableCandidate movableCandidate2 = movableCandidate;
			Point center = deployment.Center;
			foreach (MovablePoint value in movablePoints.Values)
			{
				movableCandidate = new MovableCandidate();
				movableCandidate.point = value.point;
				movableCandidate.distanceToDst = RoleDeployment.GetDistance(target, value.point);
				movableCandidate.distanceFromSrc = Point.Distance(center, value.point);
				movableCandidate.iterationFromSrc = movablePoints[value.point.ToString()].iteration;
				MovableCandidate movableCandidate3 = movableCandidate;
				if (IsNearerMovablePoint(movableCandidate3, movableCandidate2))
				{
					movableCandidate2 = movableCandidate3;
				}
			}
			return movableCandidate2.point;
		}

		private Point GetNearestAttackablePoint(RoleDeployment deployment, RoleDeployment target, float attackRange, Dictionary<string, MovablePoint> movablePoints)
		{
			AttackableCandidate attackableCandidate = new AttackableCandidate();
			attackableCandidate.distanceFromSrc = float.MaxValue;
			attackableCandidate.iterationFromSrc = int.MaxValue;
			AttackableCandidate attackableCandidate2 = attackableCandidate;
			Point center = deployment.Center;
			attackRange = MapUtil.AttackRange(attackRange);
			foreach (MovablePoint value in movablePoints.Values)
			{
				deployment.Center = value.point;
				if (IsAttackable(deployment, target, attackRange))
				{
					attackableCandidate = new AttackableCandidate();
					attackableCandidate.point = value.point;
					attackableCandidate.distanceFromSrc = Point.Distance(center, value.point);
					attackableCandidate.iterationFromSrc = movablePoints[value.point.ToString()].iteration;
					AttackableCandidate attackableCandidate3 = attackableCandidate;
					if (IsNearerAttackablePoint(attackableCandidate3, attackableCandidate2))
					{
						attackableCandidate2 = attackableCandidate3;
					}
				}
			}
			deployment.Center = center;
			return attackableCandidate2.point;
		}
	}
}
