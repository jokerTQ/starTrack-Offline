using UnityEngine;

namespace Dungeon2
{
	public interface IDungeonInteract
	{
		string GetUId();

		int GetIId();

		string GetName();

		Transform GetTransform();

		Vector3 GetPosition();

		int GetUnitType();

		bool GetStatus();
	}
}
