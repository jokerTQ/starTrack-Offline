using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2
{
	public class AStar : IPathAlgorism
	{
		private PriorityQueue<IGridNode> _openList;

		private HashSet<IGridNode> _closeList;

		private IGridNodeHolder<IGridNode> _nodeHolder;

		private List<IGridNode> _neighbors;

		private List<IGridNode> _bodyNodes;

		public AStar(IGridNodeHolder<IGridNode> nodeHolder)
		{
			_nodeHolder = nodeHolder;
		}

		public void Release()
		{
			_nodeHolder = null;
			_neighbors = null;
			_bodyNodes = null;
			if (_openList != null)
			{
				_openList.Relese();
				_openList = null;
			}
			if (_closeList != null)
			{
				_closeList.Clear();
				_closeList = null;
			}
			if (_neighbors != null)
			{
				_neighbors.Clear();
				_neighbors = null;
			}
		}

		private IGridNode GetNode(Vector3 a_vWorldPos)
		{
			int x = Mathf.FloorToInt(a_vWorldPos.x);
			int y = Mathf.FloorToInt(a_vWorldPos.z);
			return _nodeHolder.GetNode(x, y);
		}

		public List<Vector3> FindPath(PathAlgorithmRequest request)
		{
			Vector3 start = request.start;
			Vector3 end = request.end;
			int bodyRange = request.bodyRange;
			IGridNode gridNode = _nodeHolder.GetNode(DungeonUtil.GetFloorX(start), DungeonUtil.GetFloorY(start));
			IGridNode node = _nodeHolder.GetNode(DungeonUtil.GetFloorX(end), DungeonUtil.GetFloorY(end));
			if (_openList == null)
			{
				_openList = new PriorityQueue<IGridNode>();
			}
			if (_closeList == null)
			{
				_closeList = new HashSet<IGridNode>();
			}
			_openList.Clear();
			_closeList.Clear();
			if (gridNode == null)
			{
				int num = (int)start.x;
				int num2 = (int)start.z;
				DebugTool.Log("[A*] Create Node: {0}, {1}", num, num2);
				gridNode = _nodeHolder.CreateNode(num, num2, false);
			}
			List<Vector3> result = new List<Vector3>();
			gridNode.Cost = 0;
			gridNode.ParentNode = gridNode.Key;
			_openList.Enqueue(gridNode);
			while (!_openList.isEmpty())
			{
				IGridNode gridNode2 = _openList.Dequeue();
				_closeList.Add(gridNode2);
				if (gridNode2 == node)
				{
					DebugTool.Log("Path found");
					result = GetFinalPath(gridNode, node, end);
					break;
				}
				_nodeHolder.GetNeighboringNodes(gridNode2.WorldPosition, 3, ref _neighbors);
				int count = _neighbors.Count;
				for (int i = 0; i < count; i++)
				{
					IGridNode gridNode3 = _neighbors[i];
					if (gridNode3 == null || _closeList.Contains(gridNode3) || (!gridNode3.IsMovable && gridNode3 != node) || (bodyRange > 1 && !CheckBodySizeNodeValid(gridNode3, bodyRange)))
					{
						continue;
					}
					int cost = gridNode2.Cost + GetManhattenDistance(gridNode2, gridNode3);
					if (!_openList.Contains(gridNode3))
					{
						gridNode3.Cost = cost;
						gridNode3.ParentNode = gridNode2.Key;
						if (!_openList.Contains(gridNode3))
						{
							_openList.Enqueue(gridNode3);
						}
					}
				}
			}
			return result;
		}

		private bool CheckBodySizeNodeValid(IGridNode center, int bodyRange)
		{
			_nodeHolder.GetNeighboringNodes(center.WorldPosition, bodyRange, ref _bodyNodes);
			int count = _bodyNodes.Count;
			for (int i = 0; i < count; i++)
			{
				IGridNode gridNode = _bodyNodes[i];
				if (gridNode == null || !gridNode.IsMovable)
				{
					return false;
				}
			}
			return true;
		}

		private List<Vector3> GetFinalPath(IGridNode a_StartingNode, IGridNode a_EndNode, Vector3 a_TargetPos)
		{
			List<Vector3> list = new List<Vector3>();
			IGridNode gridNode = a_EndNode;
			while (gridNode != a_StartingNode)
			{
				list.Add(gridNode.WorldPosition);
				IGridNode node = _nodeHolder.GetNode(gridNode.ParentNode.x, gridNode.ParentNode.y);
				gridNode = node;
			}
			list.Reverse();
			if (list.Count >= 1)
			{
				list[list.Count - 1] = a_TargetPos;
			}
			return list;
		}

		private int GetManhattenDistance(IGridNode nodeA, IGridNode nodeB)
		{
			int num = Mathf.Abs(nodeA.X - nodeB.X);
			int num2 = Mathf.Abs(nodeA.Y - nodeB.Y);
			return num + num2;
		}
	}
}
