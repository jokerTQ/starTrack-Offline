using System;
using System.Collections.Generic;

namespace Game.Common
{
	public class AStarAlgorithm : MapAlgorithmBase
	{
		public enum DistanceType
		{
			DeploymentToTarget,
			CenterToTarget
		}

		public enum SortType
		{
			SortByCostToGoal,
			SortByTotalCost
		}

		public delegate bool SortCondition(AStarNode a, AStarNode b);

		private RoleDeployment _argumentRole;

		private Point _operationPos = new Point();

		public Func<RoleDeployment, RoleDeployment, Point, float> CustomGoalCostEstimator { get; set; }

		public Func<RoleDeployment, RoleDeployment, Point, Point, float> CustomTraverseCostEstimator { get; set; }

		public SortType UseSortType { get; set; }

		public DistanceType UseDistanceType { get; set; }

		public bool UseCostLimit { get; set; }

		public float CostLimit { get; set; }

		public AStarAlgorithm()
			: this(SortType.SortByTotalCost, bevelThrough: false)
		{
		}

		public AStarAlgorithm(SortType type, bool bevelThrough)
		{
			UseSortType = type;
			UseDistanceType = DistanceType.CenterToTarget;
			UseCostLimit = false;
			CostLimit = 0f;
			base.BevelThrough = bevelThrough;
		}

		public AStarResult PathFinding2(RoleDeployment start, Point goal)
		{
			return PathFinding2(start, new RoleDeployment(EnDeploymentSize.One)
			{
				Center = goal
			});
		}

		private AStarResult PathFinding2(RoleDeployment start, RoleDeployment goal)
		{
			_argumentRole = start;
			HashSet<AStarNode> hashSet = new HashSet<AStarNode>();
			HashSet<AStarNode> hashSet2 = new HashSet<AStarNode>();
			Dictionary<AStarNode, AStarNode> dictionary = new Dictionary<AStarNode, AStarNode>();
			Dictionary<AStarNode, float> dictionary2 = new Dictionary<AStarNode, float>();
			Dictionary<AStarNode, float> dictionary3 = new Dictionary<AStarNode, float>();
			AStarNode aStarNode = (AStarNode)base.MapObj.NodeMap[start.Center.x, start.Center.y];
			hashSet2.Add(aStarNode);
			dictionary2[aStarNode] = 0f;
			dictionary3[aStarNode] = EstimateGoalCost(start, goal, aStarNode);
			AStarResult aStarResult;
			while (hashSet2.Count > 0)
			{
				AStarNode nodeWithLowestCost = GetNodeWithLowestCost(hashSet2, dictionary3);
				if (goal.IsBody(nodeWithLowestCost.Position))
				{
					aStarResult = new AStarResult();
					aStarResult.path = ReconstructPath(dictionary, nodeWithLowestCost);
					aStarResult.isFinish = true;
					return aStarResult;
				}
				hashSet2.Remove(nodeWithLowestCost);
				hashSet.Add(nodeWithLowestCost);
				foreach (AStarNode item in IterateNeighborNode(nodeWithLowestCost))
				{
					if (!hashSet.Contains(item) && CanThrough(nodeWithLowestCost.Position, item.Position) && BodyMovableCheck(item.Position.x, item.Position.y, start))
					{
						float num = EstimateTraverseCost(start, goal, nodeWithLowestCost, item);
						float num2 = dictionary2[nodeWithLowestCost] + num;
						if (!hashSet2.Contains(item))
						{
							hashSet2.Add(item);
						}
						else if (num2 >= dictionary2[item])
						{
							continue;
						}
						dictionary[item] = nodeWithLowestCost;
						dictionary2[item] = num2;
						dictionary3[item] = num2 + EstimateGoalCost(start, goal, item);
					}
				}
			}
			aStarResult = new AStarResult();
			aStarResult.path = new List<Point> { aStarNode.Position };
			return aStarResult;
		}

		private bool IsLowerCost(AStarNode node1, float cost1, AStarNode node2, float cost2)
		{
			if (cost1 == cost2 && node2 != null)
			{
				return (node2.Position.x != node1.Position.x) ? (node2.Position.x < node1.Position.x) : (node2.Position.y < node1.Position.y);
			}
			return cost1 < cost2;
		}

		private float EstimateGoalCost(RoleDeployment start, RoleDeployment goal, AStarNode node)
		{
			float v = ((CustomGoalCostEstimator == null) ? Point.Distance(node.Position, goal.Center) : CustomGoalCostEstimator(start, goal, node.Position));
			return MapUtil.NormalizeFloatingPoint(v);
		}

		private float EstimateTraverseCost(RoleDeployment start, RoleDeployment goal, AStarNode fromNode, AStarNode toNode)
		{
			float v = ((CustomTraverseCostEstimator == null) ? Point.Distance(fromNode.Position, toNode.Position) : CustomTraverseCostEstimator(start, goal, fromNode.Position, toNode.Position));
			return MapUtil.NormalizeFloatingPoint(v);
		}

		private IEnumerable<AStarNode> IterateNeighborNode(AStarNode node)
		{
			Point p = node.Position;
			for (int i = p.x - 1; i <= p.x + 1; i++)
			{
				for (int j = p.y - 1; j <= p.y + 1; j++)
				{
					if ((i != p.x || j != p.y) && !base.MapObj.IsOverflow(i, j))
					{
						yield return (AStarNode)base.MapObj.NodeMap[i, j];
					}
				}
			}
		}

		private AStarNode GetNodeWithLowestCost(HashSet<AStarNode> set, Dictionary<AStarNode, float> scoreMap)
		{
			AStarNode aStarNode = null;
			float cost = float.MaxValue;
			using (IEnumerator<AStarNode> enumerator = (IEnumerator<AStarNode>)(object)set.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AStarNode current = enumerator.Current;
					if (scoreMap.ContainsKey(current))
					{
						float num = scoreMap[current];
						if (IsLowerCost(current, num, aStarNode, cost))
						{
							aStarNode = current;
							cost = num;
						}
					}
				}
				return aStarNode;
			}
		}

		private List<Point> ReconstructPath(Dictionary<AStarNode, AStarNode> cameFrom, AStarNode node)
		{
			List<Point> list = new List<Point>();
			list.Add(node.Position);
			List<Point> list2 = list;
			while (cameFrom.ContainsKey(node))
			{
				node = cameFrom[node];
				list2.Insert(0, node.Position);
			}
			return list2;
		}

		private void Sort(List<AStarNode> nodeList, SortCondition condition)
		{
			for (int i = 0; i < nodeList.Count - 1; i++)
			{
				for (int j = 0; j < nodeList.Count - 1 - i; j++)
				{
					if (!condition(nodeList[j], nodeList[j + 1]))
					{
						AStarNode value = nodeList[j];
						nodeList[j] = nodeList[j + 1];
						nodeList[j + 1] = value;
					}
				}
			}
		}

		private bool ConditionTotalCost(AStarNode a, AStarNode b)
		{
			if (a.TotalCost != b.TotalCost)
			{
				return a.TotalCost < b.TotalCost;
			}
			if ((a.CostFromStart > a.LimitRange) ^ (b.CostFromStart > b.LimitRange))
			{
				if (a.CostFromStart > a.LimitRange)
				{
					return false;
				}
				return true;
			}
			return ConditionPosition(a, b);
		}

		private bool ConditionCostToGoal(AStarNode a, AStarNode b)
		{
			if (a.CostToGoal != b.CostToGoal)
			{
				return a.CostToGoal < b.CostToGoal;
			}
			return ConditionPosition(a, b);
		}

		private bool ConditionPosition(AStarNode a, AStarNode b)
		{
			if (a.Position.x != b.Position.x)
			{
				return a.Position.x < b.Position.x;
			}
			return a.Position.y < b.Position.y;
		}

		private void DoSort(List<AStarNode> nodeList)
		{
			if (UseSortType == SortType.SortByTotalCost)
			{
				Sort(nodeList, ConditionTotalCost);
			}
			else if (UseSortType == SortType.SortByCostToGoal)
			{
				Sort(nodeList, ConditionCostToGoal);
			}
		}

		private int GetNormalizedDistance(RoleDeployment a, RoleDeployment b)
		{
			float v = 0f;
			if (UseDistanceType == DistanceType.DeploymentToTarget)
			{
				v = RoleDeployment.GetDistance(a, b);
			}
			else if (UseDistanceType == DistanceType.CenterToTarget)
			{
				v = Point.Distance(a.Center, b.Center);
			}
			return MapUtil.NormalizeFloatingPoint(v);
		}

		private List<Point> MakePath(AStarNode goal)
		{
			AStarNode aStarNode = goal;
			List<Point> list = new List<Point>();
			while (aStarNode != null)
			{
				list.Insert(0, new Point(aStarNode.Position));
				aStarNode = aStarNode.Parent;
			}
			return list;
		}

		public AStarResult PathFinding(Point start, Point goal)
		{
			return PathFinding(start, goal, 0f);
		}

		public AStarResult PathFinding(Point start, Point goal, float goalEffectiveRange)
		{
			RoleDeployment roleDeployment = new RoleDeployment(EnDeploymentSize.One);
			roleDeployment.Center = start;
			RoleDeployment roleDeployment2 = new RoleDeployment(EnDeploymentSize.One);
			roleDeployment2.Center = goal;
			return PathFinding(roleDeployment, roleDeployment2, goalEffectiveRange);
		}

		public AStarResult PathFinding(RoleDeployment startDeployment, Point goal)
		{
			return PathFinding(startDeployment, goal, 0f);
		}

		public AStarResult PathFinding(RoleDeployment startDeployment, Point goal, float goalEffectiveRange)
		{
			RoleDeployment roleDeployment = new RoleDeployment(EnDeploymentSize.One);
			roleDeployment.Center = goal;
			return PathFinding(startDeployment, roleDeployment, goalEffectiveRange);
		}

		public AStarResult PathFinding(RoleDeployment startDeployment, RoleDeployment goalDeployment, float goalEffectiveRange, float limitRange = float.MaxValue)
		{
			_argumentRole = startDeployment;
			goalEffectiveRange = MapUtil.NormalizeAttackRange(goalEffectiveRange);
			limitRange = MapUtil.NormalizeFloatingPoint(limitRange);
			AStarResult aStarResult = new AStarResult();
			List<AStarNode> list = new List<AStarNode>();
			List<AStarNode> list2 = new List<AStarNode>();
			RoleDeployment roleDeployment = new RoleDeployment(startDeployment.SizeType);
			AStarNode aStarNode = (AStarNode)base.MapObj.NodeMap[startDeployment.Center.x, startDeployment.Center.y];
			aStarNode.Parent = null;
			aStarNode.CostFromStart = 0f;
			aStarNode.LimitRange = limitRange;
			roleDeployment.Center = startDeployment.Center;
			aStarNode.CostToGoal = GetNormalizedDistance(roleDeployment, goalDeployment);
			list.Insert(0, aStarNode);
			while (list.Count > 0)
			{
				AStarNode aStarNode2 = list[0];
				roleDeployment.Center = aStarNode2.Position;
				if ((float)GetNormalizedDistance(roleDeployment, goalDeployment) <= goalEffectiveRange)
				{
					aStarResult.path = MakePath(aStarNode2);
					aStarResult.isFinish = true;
					return aStarResult;
				}
				int x = aStarNode2.Position.x;
				int y = aStarNode2.Position.y;
				for (int i = x - 1; i <= x + 1; i++)
				{
					for (int j = y - 1; j <= y + 1; j++)
					{
						if (base.MapObj.IsOverflow(i, j))
						{
							continue;
						}
						AStarNode aStarNode3 = (AStarNode)base.MapObj.NodeMap[i, j];
						if (aStarNode3 == aStarNode2 || !CanThrough(aStarNode2.Position, aStarNode3.Position) || !BodyMovableCheck(i, j, startDeployment))
						{
							continue;
						}
						int num = MapUtil.NormalizeFloatingPoint(Point.Distance(x, y, i, j));
						int num2 = (int)(aStarNode2.CostFromStart + (float)num);
						if ((!UseCostLimit || num2 <= MapUtil.NormalizeFloatingPoint(CostLimit)) && ((!list.Contains(aStarNode3) && !list2.Contains(aStarNode3)) || !(aStarNode3.CostFromStart <= (float)num2)))
						{
							aStarNode3.Parent = aStarNode2;
							aStarNode3.CostFromStart = num2;
							aStarNode3.LimitRange = limitRange;
							roleDeployment.Center = aStarNode3.Position;
							aStarNode3.CostToGoal = GetNormalizedDistance(roleDeployment, goalDeployment);
							if (list2.Contains(aStarNode3))
							{
								list2.Remove(aStarNode3);
							}
							if (!list.Contains(aStarNode3))
							{
								list.Insert(0, aStarNode3);
							}
						}
					}
				}
				list.Remove(aStarNode2);
				list2.Add(aStarNode2);
				DoSort(list);
			}
			DoSort(list2);
			aStarResult.path = MakePath(list2[0]);
			aStarResult.isFinish = false;
			return aStarResult;
		}

		protected override bool MoveCondition(int x, int y)
		{
			_operationPos.SetPoint(x, y);
			return ((CommonNodeBase)base.MapObj.NodeMap[x, y]).Movable || _argumentRole.IsBody(_operationPos);
		}

		public override IList<Point> ComputingStart(IAlgorithmArgument<Point> algorithmArgs, params object[] args)
		{
			AlgorithmArgument algorithmArgument = (AlgorithmArgument)algorithmArgs;
			AStarResult aStarResult = PathFinding(algorithmArgument.Deployment, algorithmArgument.Target, algorithmArgument.Range);
			return aStarResult.path;
		}
	}
}
