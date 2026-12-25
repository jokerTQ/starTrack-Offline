using Game.Common;
using UnityEngine;

namespace Dungeon2
{
	public class GridNode : INode, IGridNode, IPriorityNode
	{
		public Point Key { get; set; }

		public bool IsMovable { get; set; }

		public Vector3 WorldPosition { get; set; }

		public Point ParentNode { get; set; }

		public int Cost { get; set; }

		public int X => Key.x;

		public int Y => Key.y;

		public float GetPriority()
		{
			return Cost;
		}

		public override string ToString()
		{
			return $"{Key}";
		}
	}
}
