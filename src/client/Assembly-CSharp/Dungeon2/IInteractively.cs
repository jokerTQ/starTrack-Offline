using UnityEngine;

namespace Dungeon2
{
	public interface IInteractively
	{
		InteractRangeSetting GetInteractRangeSetting(InteractType interactedType);

		Vector3 GetPosition();

		Vector3 GetForward();
	}
}
