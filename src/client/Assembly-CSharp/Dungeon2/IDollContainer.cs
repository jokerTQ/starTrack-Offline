using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2
{
	public interface IDollContainer
	{
		int Order { get; }

		void SetDoll(IDungeonDoll doll);

		IDungeonDoll GetDoll();

		void Init();

		void Release();

		void OnUpdate();

		void StartMove(List<Vector3> positionNodes);

		void StopMove();

		void Attack();

		void Hurt();

		void Interact();
	}
}
