using System;
using Game.Battle.Skill.Cinematic.Util;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Snapshot
{
	public abstract class BscSnapshoter<T> : IBscSnapshoter where T : UnityEngine.Object
	{
		public bool IsSnapshotted { get; private set; }

		public virtual Func<object, T> TargetGetter { get; protected set; }

		public BscSnapshoter()
		{
			IsSnapshotted = false;
			TargetGetter = TryGetGameObjectOrComponent;
		}

		public void Snapshot(object target)
		{
			if (IsSnapshotted)
			{
				return;
			}
			if (TargetGetter == null)
			{
				OnSnapshot((T)null);
				IsSnapshotted = true;
				return;
			}
			T val = TargetGetter(target);
			if (val != null)
			{
				OnSnapshot(val);
				IsSnapshotted = true;
			}
		}

		public void Apply(object target)
		{
			if (!IsSnapshotted)
			{
				return;
			}
			if (TargetGetter == null)
			{
				OnApply((T)null);
				return;
			}
			T val = TargetGetter(target);
			if (val != null)
			{
				OnApply(val);
			}
		}

		protected virtual void OnSnapshot(T target)
		{
		}

		protected virtual void OnApply(T target)
		{
		}

		private T TryGetGameObjectOrComponent(object target)
		{
			Type typeFromHandle = typeof(T);
			target = ((typeFromHandle != typeof(GameObject) && !typeFromHandle.IsSubclassOf(typeof(GameObject))) ? ((UnityEngine.Object)BscUtil.TryGetComponent(target, typeFromHandle)) : ((UnityEngine.Object)BscUtil.TryGetGameObject(target)));
			return target as T;
		}
	}
}
