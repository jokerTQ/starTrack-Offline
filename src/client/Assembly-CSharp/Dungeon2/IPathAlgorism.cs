using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2
{
	public interface IPathAlgorism
	{
		List<Vector3> FindPath(PathAlgorithmRequest request);

		void Release();
	}
}
