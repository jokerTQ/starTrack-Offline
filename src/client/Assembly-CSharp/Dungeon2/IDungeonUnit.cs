using UnityEngine;

namespace Dungeon2
{
	public interface IDungeonUnit
	{
		Vector3 GetPosition();

		Vector3 GetForward();

		string GetName();

		int GetUnitType();

		string GetUId();

		int GetSize();

		bool IsUnlock();

		InteractType GetInteractedType();

		bool IsActive();
	}
}
