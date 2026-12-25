using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2
{
	public class MapCtrler
	{
		private int _worldSize;

		private GridNodeHolder _nodeHolder;

		private PathFinder _pathAlgorism;

		private Dictionary<int, GameObject> _roomModels;

		private IVisionValidator _validator;

		private PathAlgorithmRequest _reuqest = new PathAlgorithmRequest();

		private List<IGridNode> _roundNodes;

		public void SetRoom(int spaceId, GameObject room)
		{
			if (_roomModels == null)
			{
				_roomModels = new Dictionary<int, GameObject>();
			}
			_roomModels[spaceId] = room;
		}

		public GameObject GetRoom(int spaceId)
		{
			if (_roomModels == null)
			{
				return null;
			}
			if (!_roomModels.ContainsKey(spaceId))
			{
				DebugTool.LogError("Get Room by sapceId fail: spaceId:{0}", spaceId);
				return null;
			}
			return _roomModels[spaceId];
		}

		public bool CheckLineOfSightPass(Vector3 vStart, Vector3 vEnd)
		{
			IGridNode node = _nodeHolder.GetNode(DungeonUtil.GetFloorX(vStart), DungeonUtil.GetFloorY(vStart));
			IGridNode node2 = _nodeHolder.GetNode(DungeonUtil.GetFloorX(vEnd), DungeonUtil.GetFloorY(vEnd));
			return _validator != null && _validator.Valid(node, node2);
		}

		public List<Vector3> FindPath(Vector3 start, Vector3 target, int bodySize = 1)
		{
			_reuqest.start = start;
			_reuqest.end = target;
			_reuqest.bodyRange = bodySize;
			List<Vector3> list = _pathAlgorism.FindPath(_reuqest);
			if (list.Count <= 0)
			{
				int num = Mathf.CeilToInt(Vector3.Distance(start, target));
				if (start != target && num == 0 && _nodeHolder.IsTargetValid(target))
				{
					list.Add(target);
				}
			}
			return list;
		}

		public Vector3 GetRoundValidPos(Vector3 target)
		{
			if (_nodeHolder.IsTargetValid(target))
			{
				return target;
			}
			if (_roundNodes == null)
			{
				_roundNodes = new List<IGridNode>();
			}
			_roundNodes.Clear();
			_nodeHolder.GetNeighboringNodes(target, 3, ref _roundNodes);
			float num = float.MaxValue;
			Vector3 result = target;
			for (int i = 0; i < _roundNodes.Count; i++)
			{
				IGridNode gridNode = _roundNodes[i];
				if (gridNode != null && gridNode.IsMovable)
				{
					float num2 = Vector3.Distance(target, gridNode.WorldPosition);
					if (num2 < num)
					{
						num = num2;
						result = gridNode.WorldPosition;
					}
				}
			}
			return result;
		}

		public void GetNeighboringNodes(Vector3 pos, int range, ref List<IGridNode> neighborNodes)
		{
			_nodeHolder.GetNeighboringNodes(pos, range, ref neighborNodes);
		}

		public void Init(int worldSize)
		{
			_worldSize = worldSize;
			_nodeHolder = new GridNodeHolder(worldSize);
			_nodeHolder.CreateNodeArray();
			_validator = new BresenhamVisionValidator(_nodeHolder);
			_pathAlgorism = new PathFinder(new ThetaStar(_validator, _nodeHolder));
		}

		public bool IsMovable(Vector3 pos)
		{
			return _nodeHolder.IsTargetValid(pos);
		}

		public void Release()
		{
			if (_pathAlgorism != null)
			{
				_pathAlgorism.Release();
				_pathAlgorism = null;
			}
			if (_nodeHolder != null)
			{
				_nodeHolder.Release();
				_nodeHolder = null;
			}
			if (_roomModels != null)
			{
				_roomModels.Clear();
				_roomModels = null;
			}
		}

		public void SetMovable(Vector3 pos, bool movable)
		{
			int x = Mathf.FloorToInt(pos.x);
			int y = Mathf.FloorToInt(pos.z);
			IGridNode node = _nodeHolder.GetNode(x, y);
			node.IsMovable = movable;
			_nodeHolder.CreateNode(node.Key.x, node.Key.y, node.IsMovable);
		}

		public IGridNode GetNode(int x, int y)
		{
			return _nodeHolder.GetNode(x, y);
		}
	}
}
