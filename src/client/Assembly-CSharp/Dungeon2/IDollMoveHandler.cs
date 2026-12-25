using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2
{
	public interface IDollMoveHandler
	{
		void StartMove(List<Vector3> positionNodes);

		void StopMove();

		void OnUpdate();

		void Release();
	}
}
