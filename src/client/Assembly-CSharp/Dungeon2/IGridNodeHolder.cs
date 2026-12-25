using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2
{
	public interface IGridNodeHolder<T>
	{
		void GetNeighboringNodes(Vector3 pos, int range, ref List<T> neighborNodes);

		T GetNode(int x, int y);

		T CreateNode(int x, int y, params object[] args);

		void Release();
	}
}
