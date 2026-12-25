using System;
using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Timeline;
using Game.Battle.Skill.Cinematic.Util;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic
{
	public sealed class BscPlayCmd
	{
		public sealed class TrackOverrideTarget
		{
			public UnityEngine.Object Target { get; private set; }

			public bool OriginalActiveSelf { get; private set; }

			public Transform OriginalParent { get; private set; }

			public Vector3 OriginalPosition { get; private set; }

			public Quaternion OriginalRotation { get; private set; }

			public Vector3 OriginalScale { get; private set; }

			public TrackOverrideTarget(UnityEngine.Object target)
			{
				Target = target;
				Transform transform = BscUtil.TryGetComponent<Transform>(target);
				if (transform != null)
				{
					OriginalActiveSelf = transform.gameObject.activeSelf;
					OriginalParent = ((!(transform.parent != null)) ? null : transform.parent);
					OriginalPosition = transform.position;
					OriginalRotation = transform.rotation;
					OriginalScale = transform.localScale;
				}
			}
		}

		private Dictionary<BscTrackKind, IList<TrackOverrideTarget>> _trackOverrideTargets;

		private Type _behaviourTp;

		public Type BehaviourType => _behaviourTp;

		public Vector3 SkillAimpoint { get; set; }

		public int FirstFrame { get; set; }

		public int NumFrames { get; set; }

		public BscPlayOptions Options { get; set; }

		public Action<BscDirector, bool, bool> OnTakeBegan { get; set; }

		public Action<BscDirector, bool, bool> OnTakeEnded { get; set; }

		public Action<BscDirector> OnStopped { get; set; }

		public Action<BscDirector, UnityEngine.Object, UnityEngine.Object> OnHit { get; set; }

		public Action<BscDirector, float, UnityEngine.Object> OnKnockback { get; set; }

		public Action<BscDirector, BscTagKind, BscTagData> OnTag { get; set; }

		public BscPlayCmd(Type behaviourTp = null)
		{
			_behaviourTp = behaviourTp;
			_trackOverrideTargets = new Dictionary<BscTrackKind, IList<TrackOverrideTarget>>(BscTrackKindComparer.CommInst);
			SkillAimpoint = Vector3.zero;
			FirstFrame = 0;
			NumFrames = 0;
			Options = BscPlayOptions.None;
			OnTakeBegan = null;
			OnTakeEnded = null;
			OnStopped = null;
			OnHit = null;
			OnKnockback = null;
			OnTag = null;
		}

		~BscPlayCmd()
		{
			_behaviourTp = null;
			OnTakeBegan = null;
			OnTakeEnded = null;
			OnStopped = null;
			OnHit = null;
			OnKnockback = null;
			OnTag = null;
		}

		public BscTrackKind[] GetTrackKindsToOverride()
		{
			BscTrackKind[] array = new BscTrackKind[_trackOverrideTargets.Keys.Count];
			_trackOverrideTargets.Keys.CopyTo(array, 0);
			return array;
		}

		public TrackOverrideTarget[] GetTrackTargetsToOverride(BscTrackKind kind)
		{
			IList<TrackOverrideTarget> value = null;
			if (_trackOverrideTargets.TryGetValue(kind, out value))
			{
				return value.ToArray();
			}
			return new TrackOverrideTarget[0];
		}

		public void SetTrackTargetsToOverride(BscTrackKind kind, params UnityEngine.Object[] targets)
		{
			OverrideTrackTargets(kind, targets);
		}

		public void SetTrackTargetsToOverride(BscTrackKind kind, IList<UnityEngine.Object> targets)
		{
			OverrideTrackTargets(kind, targets);
		}

		public void SetTrackTargetsToOverride(BscTrackKind kind, params TrackOverrideTarget[] targets)
		{
			OverrideTrackTargets(kind, targets);
		}

		public void SetTrackTargetsToOverride(BscTrackKind kind, IList<TrackOverrideTarget> targets)
		{
			OverrideTrackTargets(kind, targets);
		}

		public Dictionary<BscTrackKind, IList<TrackOverrideTarget>>.Enumerator IEnuTrackTargetsToOverride()
		{
			return _trackOverrideTargets.GetEnumerator();
		}

		public IEnumerator<TrackOverrideTarget> IEnuTrackTargetsToOverride(BscTrackKind kind)
		{
			IList<TrackOverrideTarget> value = null;
			if (!_trackOverrideTargets.TryGetValue(kind, out value))
			{
				return null;
			}
			return value.GetEnumerator();
		}

		private void OverrideTrackTargets(BscTrackKind kind, IList<UnityEngine.Object> targets)
		{
			TrackOverrideTarget[] array = new TrackOverrideTarget[targets.Count];
			for (int i = 0; i < targets.Count; i++)
			{
				array[i] = new TrackOverrideTarget(targets[i]);
			}
			_trackOverrideTargets[kind] = array;
		}

		private void OverrideTrackTargets(BscTrackKind kind, IList<TrackOverrideTarget> targets)
		{
			_trackOverrideTargets[kind] = targets.ToArray();
		}
	}
}
