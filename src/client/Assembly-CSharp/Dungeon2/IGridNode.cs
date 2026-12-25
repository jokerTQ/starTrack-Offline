using Game.Common;
using UnityEngine;

namespace Dungeon2
{
	public interface IGridNode : INode, IPriorityNode
	{
		Point Key { get; set; }

		bool IsMovable { get; set; }

		Vector3 WorldPosition { get; set; }

		Point ParentNode { get; set; }

		int Cost { get; set; }
	}
}
