using System.Collections.Generic;
using Game.Common;
using Game.Core.Extension;
using UnityEngine;

namespace Dungeon2
{
	public class ThetaStar : IPathAlgorism
	{
		private PriorityQueue<IGridNode> _openList;

		private PriorityQueue<IGridNode> _openList2;

		private List<IGridNode> _closeList;

		private List<IGridNode> _closeList2;

		private IGridNodeHolder<IGridNode> _nodeHolder;

		private List<IGridNode> _neighbors;

		private List<IGridNode> _bodyNodes;

		private IVisionValidator _visionValidator;

		public ThetaStar(IVisionValidator visionValidator, IGridNodeHolder<IGridNode> nodeHolder)
		{
			_nodeHolder = nodeHolder;
			_visionValidator = visionValidator;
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
			if (_openList2 != null)
			{
				_openList2.Relese();
				_openList2 = null;
			}
			if (_closeList != null)
			{
				_closeList.Clear();
				_closeList = null;
			}
			if (_closeList2 != null)
			{
				_closeList2.Clear();
				_closeList2 = null;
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

		public List<Vector3> FindPathOld(PathAlgorithmRequest request)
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
				_closeList = new List<IGridNode>();
			}
			_openList.Clear();
			_closeList.Clear();
			if (gridNode == null)
			{
				int num = (int)start.x;
				int num2 = (int)start.z;
				Log("[Theta*] Create Node: {0}, {1}", num, num2);
				gridNode = _nodeHolder.CreateNode(num, num2, false);
			}
			List<Vector3> result = new List<Vector3>();
			gridNode.Cost = 0;
			gridNode.ParentNode = gridNode.Key;
			_openList.Enqueue(gridNode);
			Log("#Start  =>  target:{0}", node);
			if (node == null)
			{
				return result;
			}
			while (!_openList.isEmpty())
			{
				Log("###################Now open list:{0}", _openList.ToString());
				IGridNode gridNode2 = _openList.Dequeue();
				_closeList.Add(gridNode2);
				Log("#Add currentNode:{0} to close list", gridNode2.ToString());
				Log("#Now Close list", IListExtension.ToString(_closeList));
				if (gridNode2 == node)
				{
					Log("#Path found");
					result = GetFinalPath(gridNode, node, end);
					break;
				}
				_nodeHolder.GetNeighboringNodes(gridNode2.WorldPosition, 3, ref _neighbors);
				int count = _neighbors.Count;
				for (int i = 0; i < count; i++)
				{
					IGridNode gridNode3 = _neighbors[i];
					if (gridNode3 != null && !_closeList.Contains(gridNode3) && (gridNode3.IsMovable || gridNode3 == node) && (bodyRange <= 1 || CheckBodySizeNodeValid(gridNode3, bodyRange)))
					{
						if (!_openList.Contains(gridNode3))
						{
							gridNode3.Cost = int.MaxValue;
							gridNode3.ParentNode = null;
						}
						Log("Neighbor:{0}", gridNode3);
						UpdateVertext(gridNode2, gridNode3, _openList);
					}
				}
			}
			return result;
		}

		public List<Vector3> FindPath(PathAlgorithmRequest request)
		{
			Vector3 start = request.start;
			Vector3 end = request.end;
			int bodyRange = request.bodyRange;
			IGridNode gridNode = _nodeHolder.GetNode(DungeonUtil.GetFloorX(start), DungeonUtil.GetFloorY(start));
			IGridNode gridNode2 = _nodeHolder.GetNode(DungeonUtil.GetFloorX(end), DungeonUtil.GetFloorY(end));
			if (_openList == null)
			{
				_openList = new PriorityQueue<IGridNode>();
			}
			if (_openList2 == null)
			{
				_openList2 = new PriorityQueue<IGridNode>();
			}
			if (_closeList == null)
			{
				_closeList = new List<IGridNode>();
			}
			if (_closeList2 == null)
			{
				_closeList2 = new List<IGridNode>();
			}
			_openList.Clear();
			_openList2.Clear();
			_closeList.Clear();
			_closeList2.Clear();
			if (gridNode == null)
			{
				int num = (int)start.x;
				int num2 = (int)start.z;
				Log("[Theta*] Create Node: {0}, {1}", num, num2);
				gridNode = _nodeHolder.CreateNode(num, num2, false);
			}
			if (gridNode2 != null && !gridNode2.IsMovable)
			{
				_nodeHolder.GetNeighboringNodes(gridNode2.WorldPosition, 3, ref _neighbors);
				gridNode2 = null;
				int count = _neighbors.Count;
				for (int i = 0; i < count; i++)
				{
					IGridNode gridNode3 = _neighbors[i];
					if (gridNode3 != null && gridNode3.IsMovable)
					{
						gridNode2 = gridNode3;
						break;
					}
				}
			}
			List<Vector3> list = new List<Vector3>();
			gridNode.Cost = 0;
			gridNode.ParentNode = gridNode.Key;
			_openList.Enqueue(gridNode);
			Log("#Start  =>  target:{0}", gridNode2);
			bool flag = false;
			if (gridNode2 == null)
			{
				return list;
			}
			gridNode2.Cost = 0;
			gridNode2.ParentNode = gridNode2.Key;
			_openList2.Enqueue(gridNode2);
			while (!_openList.isEmpty())
			{
				flag = false;
				int num3 = int.MaxValue;
				Log("###################Now open list:{0}", _openList.ToString());
				IGridNode gridNode4 = _openList.Dequeue();
				_closeList.Add(gridNode4);
				Log("#Add currentNode:{0} to close list", gridNode4.ToString());
				Log("#Now Close list", IListExtension.ToString(_closeList));
				if (gridNode4 == gridNode2)
				{
					Log("#Path found");
					list = GetFinalPath(gridNode, gridNode2, end);
					break;
				}
				_nodeHolder.GetNeighboringNodes(gridNode4.WorldPosition, 3, ref _neighbors);
				int count2 = _neighbors.Count;
				for (int j = 0; j < count2; j++)
				{
					IGridNode gridNode5 = _neighbors[j];
					if (gridNode5 == null || _closeList.Contains(gridNode5) || !gridNode5.IsMovable || (bodyRange > 1 && !CheckBodySizeNodeValid(gridNode5, bodyRange)))
					{
						continue;
					}
					if (_openList2.Contains(gridNode5))
					{
						if (gridNode5 == gridNode2)
						{
							List<Vector3> list2 = new List<Vector3>();
							list2.Add(gridNode2.WorldPosition);
							list = list2;
							list.Add(end);
							return list;
						}
						int num4 = gridNode4.Cost + gridNode5.Cost;
						if (num4 < num3)
						{
							num3 = num4;
							list = GetFinalPath(gridNode, gridNode4);
							list.AddRange(GetFinalPath(gridNode2, gridNode5, reverse: true));
							if (list.Count >= 1)
							{
								list.Add(end);
							}
							flag = true;
						}
					}
					if (!_openList.Contains(gridNode5))
					{
						gridNode5.Cost = int.MaxValue;
						gridNode5.ParentNode = null;
					}
					Log("Neighbor:{0}", gridNode5);
					UpdateVertext(gridNode4, gridNode5, _openList);
				}
				if (flag)
				{
					return list;
				}
				if (_openList2.isEmpty())
				{
					break;
				}
				flag = false;
				num3 = int.MaxValue;
				Log("###################Now open list2:{0}", _openList2.ToString());
				IGridNode gridNode6 = _openList2.Dequeue();
				_closeList2.Add(gridNode6);
				Log("#Add currentNode:{0} to close list2", gridNode6.ToString());
				Log("#Now Close list2", IListExtension.ToString(_closeList));
				_nodeHolder.GetNeighboringNodes(gridNode6.WorldPosition, 3, ref _neighbors);
				int count3 = _neighbors.Count;
				for (int k = 0; k < count3; k++)
				{
					IGridNode gridNode7 = _neighbors[k];
					if (gridNode7 == null || _closeList2.Contains(gridNode7) || !gridNode7.IsMovable || (bodyRange > 1 && !CheckBodySizeNodeValid(gridNode7, bodyRange)))
					{
						continue;
					}
					if (_openList.Contains(gridNode7))
					{
						int num5 = gridNode6.Cost + gridNode7.Cost;
						if (num5 < num3)
						{
							num3 = num5;
							list = GetFinalPath(gridNode, gridNode7);
							list.AddRange(GetFinalPath(gridNode2, gridNode6, reverse: true));
							if (list.Count >= 1)
							{
								list.Add(end);
							}
							flag = true;
						}
					}
					if (!_openList2.Contains(gridNode7))
					{
						gridNode7.Cost = int.MaxValue;
						gridNode7.ParentNode = null;
					}
					Log("Neighbor:{0}", gridNode7);
					UpdateVertext(gridNode6, gridNode7, _openList2);
				}
				if (flag)
				{
					return list;
				}
			}
			return list;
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

		private void UpdateVertext(IGridNode current, IGridNode nbr, PriorityQueue<IGridNode> openList)
		{
			IGridNode node = _nodeHolder.GetNode(current.ParentNode.x, current.ParentNode.y);
			Log("current:{0} current_parent:{1}, neighbor:{2}", current.Key, node.Key, nbr.Key);
			int num;
			Point parentNode;
			if (_visionValidator.Valid(node, nbr))
			{
				int localCost = GetLocalCost(node, nbr);
				num = node.Cost + localCost;
				parentNode = current.ParentNode;
				Log("!!!Los (True) currParentNode.Cost({0}) + localcost(current_parent, nbr)({1}) =  cost:{2}   ", node.Cost, localCost, num);
			}
			else
			{
				int localCost = GetLocalCost(current, nbr);
				num = current.Cost + localCost;
				parentNode = current.Key;
				Log("!!!Los (False) current.Cost({0}) + localcost(current_parent, nbr)({1}) =  cost:{0}   ", current.Cost, localCost, num);
			}
			Log("nbr cost:{0}", nbr.Cost);
			if (num < nbr.Cost)
			{
				Log("nbr :{0} cost less than nbr cost({1} < {3}), reset nbr cost to {1} and parent:{2} then requeue openlist", nbr.Key, num, current.ParentNode, nbr.Cost);
				nbr.Cost = num;
				nbr.ParentNode = parentNode;
				if (openList.Contains(nbr))
				{
					openList.Remove(nbr);
				}
				openList.Enqueue(nbr);
			}
			else
			{
				Log("nbr :{0} cost large than nbr cost ({1} >= {2}) do nothing", nbr.Key, num, nbr.Cost);
			}
		}

		private int GetLocalCost(IGridNode current, IGridNode nbr)
		{
			return (int)(Vector3.Distance(current.WorldPosition, nbr.WorldPosition) * 10f);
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

		private List<Vector3> GetFinalPath(IGridNode a_StartingNode, IGridNode a_EndNode, bool reverse = false)
		{
			List<Vector3> list = new List<Vector3>();
			IGridNode gridNode = a_EndNode;
			while (gridNode != a_StartingNode)
			{
				list.Add(gridNode.WorldPosition);
				IGridNode node = _nodeHolder.GetNode(gridNode.ParentNode.x, gridNode.ParentNode.y);
				gridNode = node;
			}
			if (!reverse)
			{
				list.Reverse();
			}
			return list;
		}

		private void Log(string fmt, params object[] args)
		{
			DebugTool.Log(15, fmt, args);
		}
	}
}
