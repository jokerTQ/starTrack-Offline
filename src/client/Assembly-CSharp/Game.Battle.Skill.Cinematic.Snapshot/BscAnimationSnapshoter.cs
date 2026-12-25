using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Snapshot
{
	public sealed class BscAnimationSnapshoter : BscSnapshoter<Animator>
	{
		private sealed class StateInfo
		{
			public int NameHash { get; private set; }

			public float Normalizedtime { get; private set; }

			public StateInfo(int nameHash, float normalizedTime)
			{
				NameHash = nameHash;
				Normalizedtime = normalizedTime;
			}
		}

		private float _speed;

		private Dictionary<int, StateInfo> _states = new Dictionary<int, StateInfo>();

		protected override void OnSnapshot(Animator target)
		{
			_speed = target.speed;
			for (int i = 0; i < target.layerCount; i++)
			{
				AnimatorStateInfo currentAnimatorStateInfo = target.GetCurrentAnimatorStateInfo(i);
				_states.Add(i, new StateInfo(currentAnimatorStateInfo.nameHash, currentAnimatorStateInfo.normalizedTime));
			}
		}

		protected override void OnApply(Animator target)
		{
			target.speed = _speed;
			using (Dictionary<int, StateInfo>.Enumerator enumerator = _states.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!target.GetCurrentAnimatorStateInfo(enumerator.Current.Key).nameHash.Equals(enumerator.Current.Value.NameHash))
					{
						target.Play(enumerator.Current.Value.NameHash, enumerator.Current.Key, enumerator.Current.Value.Normalizedtime);
					}
				}
			}
		}
	}
}
