using UnityEngine;

namespace Dungeon2
{
	public interface IDungeonDoll : IDungeonUnit, IGameObject, IInteractively
	{
		void Active(bool active);

		bool IsMoving();

		void LookAt(Vector3 target);

		void SetPosition(Vector3 pos);

		void SetForward(Vector3 forward);

		new Vector3 GetPosition();

		void Attack();

		void Hurt();

		void Interact();

		void StopMoveAnim();

		void PlayMoveAnim();

		void SetStatus(bool status);

		bool GetStatus();

		void SetEnable(bool isEnable);

		bool GetEnable();
	}
}
