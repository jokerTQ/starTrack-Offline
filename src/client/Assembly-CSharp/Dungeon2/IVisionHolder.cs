using UnityEngine;

namespace Dungeon2
{
	public interface IVisionHolder
	{
		bool IsTargetValid(Vector3 target);

		int GetMaxSize();
	}
}
