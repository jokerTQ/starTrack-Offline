using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using UnityEngine;

namespace Dungeon2
{
	public class GridNodeHolder : IGridNodeHolder<IGridNode>, IVisionHolder
	{
		private int _worldSize;

		private IGridNode[][] _nodeArray;

		private List<IGridNode> _neighborNodes;

		public GridNodeHolder(int size)
		{
			_worldSize = size;
		}

		public int GetMaxSize()
		{
			return _worldSize;
		}

		public void CreateNodeArray()
		{
			FloorData floorData = SingletonBase<DungeonManager>.Instance.FloorData;
			using (Dictionary<int, FloorNodeData>.Enumerator enumerator = floorData.Rooms.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					FloorNodeData value = enumerator.Current.Value;
					RoomDefine roomDefine = RoomDefine.GetRoomDefine(enumerator.Current.Key);
					DebugTool.Log("create stage node:{0} nodes...", enumerator.Current.Key);
					if (value.Room.Nodes == null)
					{
						continue;
					}
					foreach (KeyValuePair<string, NodeData> node in value.Room.Nodes)
					{
						NodeData value2 = node.Value;
						Vector3 coordinate = value2.GetCoordinate();
						int num = (int)coordinate.x;
						int num2 = (int)coordinate.z;
						if (GetNode(num, num2) != null)
						{
							DebugTool.LogError("node has been assigned: room:{0}  x:{1} y:{2}", roomDefine.BuildingId, num, num2);
						}
						CreateNode(num, num2, value2.Movable);
					}
				}
			}
		}

		public bool IsTargetValid(Vector3 target)
		{
			int x = Mathf.FloorToInt(target.x);
			int y = Mathf.FloorToInt(target.z);
			return GetNode(x, y)?.IsMovable ?? false;
		}

		public void GetNeighboringNodes(Vector3 pos, int range, ref List<IGridNode> neighborNodes)
		{
			if (neighborNodes == null)
			{
				neighborNodes = new List<IGridNode>();
			}
			neighborNodes.Clear();
			int num = (int)pos.x;
			int num2 = (int)pos.z;
			int num3 = range / 2;
			int num4 = num - num3;
			int num5 = num2 - num3;
			int num6 = num + num3;
			int num7 = num2 + num3;
			for (int i = num4; i <= num6; i++)
			{
				for (int j = num5; j <= num7; j++)
				{
					if (i >= 0 && i < _worldSize && j >= 0 && j < _worldSize && (i != num || j != num2))
					{
						neighborNodes.Add(GetNode(i, j));
					}
				}
			}
		}

		public IGridNode GetNode(int x, int y)
		{
			if (x < 0 || y < 0 || _nodeArray == null || x >= _nodeArray.Length || _nodeArray[x] == null || y >= _nodeArray[x].Length)
			{
				return null;
			}
			return _nodeArray[x][y];
		}

		public IGridNode CreateNode(int x, int y, params object[] args)
		{
			try
			{
				IGridNode gridNode = new GridNode();
				gridNode.IsMovable = (bool)args[0];
				gridNode.WorldPosition = new Vector3(x, 0f, y) + DungeonDefine.MAP_OFFSET;
				gridNode.Key = new Point(x, y);
				if (_nodeArray == null)
				{
					_nodeArray = new IGridNode[_worldSize][];
				}
				if (_nodeArray[x] == null)
				{
					_nodeArray[x] = new IGridNode[_worldSize];
				}
				_nodeArray[x][y] = gridNode;
				return gridNode;
			}
			catch (Exception ex)
			{
				Debug.LogError($"Set Node Fail x:{x} y:{y}, msg:{ex.Message},  stack:{ex.StackTrace}");
			}
			return null;
		}

		public void Release()
		{
			_nodeArray = null;
			if (_neighborNodes != null)
			{
				_neighborNodes.Clear();
				_neighborNodes = null;
			}
		}
	}
}
