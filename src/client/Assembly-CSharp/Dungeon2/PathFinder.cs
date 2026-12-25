using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2
{
	public class PathFinder
	{
		private IPathAlgorism _algorism;

		public PathFinder(IPathAlgorism algorithm)
		{
			_algorism = algorithm;
		}

		public List<Vector3> FindPath(PathAlgorithmRequest request)
		{
			return _algorism.FindPath(request);
		}

		public void Release()
		{
			_algorism.Release();
			_algorism = null;
		}
	}
}
