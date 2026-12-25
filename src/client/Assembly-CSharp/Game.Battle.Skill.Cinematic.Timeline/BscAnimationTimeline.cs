using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Util;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscAnimationTimeline : BscTimeline
	{
		private Animator _anim;

		private int _stateStartFrame;

		private int _stateEndFrame;

		private List<float> _stateNormalizedTimeLookup;

		private bool _statePlayed;

		public override bool AutoRollbackSupport => false;

		public override bool ConcurrencySupport => false;

		public int StateLayer { get; set; }

		public string StateName { get; set; }

		public int StateLength { get; set; }

		public int StateLengthToPlay => StateEndFrame - StateStartFrame;

		public int StateStartFrame
		{
			get
			{
				return _stateStartFrame;
			}
			set
			{
				_stateStartFrame = Mathf.Clamp(value, 0, StateLength);
			}
		}

		public float StateStartNormalizedTime => GetStateNormalizedTime(StateStartFrame);

		public int StateEndFrame
		{
			get
			{
				return _stateEndFrame;
			}
			set
			{
				_stateEndFrame = Mathf.Clamp(value, StateStartFrame, StateLength);
			}
		}

		public float StateEndNormalizedTime => GetStateNormalizedTime(StateEndFrame);

		public bool Loop { get; set; }

		public int FadeDuration { get; set; }

		public AnimationCurve Speed { get; set; }

		public bool Freeze { get; set; }

		public BscAnimationTimeline(BscAnimationTimelineData data = null)
			: base(BscTimelineType.Animation, data)
		{
			_anim = null;
			_stateNormalizedTimeLookup = null;
			_statePlayed = false;
			StateLayer = ((data != null) ? data.StateLayer : 0);
			StateName = ((!(data != null)) ? string.Empty : data.StateName);
			StateLength = ((data != null) ? data.StateLength : 0);
			StateStartFrame = ((data != null) ? data.StateStartFrame : 0);
			StateEndFrame = ((data != null) ? data.StateEndFrame : 0);
			Loop = data != null && data.Loop;
			FadeDuration = ((data != null) ? data.FadeDuration : 0);
			Speed = ((!(data != null) || data.Speed == null) ? AnimationCurve.Linear(0f, 1f, 1f, 1f) : BscUtil.CopyAnimationCurve(data.Speed));
			Freeze = data != null && data.Freeze;
		}

		public new Animator GetAffectedTarget()
		{
			Animator animator = BscUtil.TryGetComponent<Animator>(base.GetAffectedTarget());
			if (animator == null)
			{
				Log.Warn("No '{0}' component found at target '{1}'", typeof(Animator).Name, base.ParentTrack.AffectedTargetUid);
			}
			return animator;
		}

		protected override void OnTimelineReset()
		{
			_anim = null;
			_stateNormalizedTimeLookup = null;
			_statePlayed = false;
		}

		protected override void OnTimelineEnter()
		{
			_anim = GetAffectedTarget();
			if (_anim == null)
			{
				return;
			}
			if (StateLengthToPlay == 0)
			{
				if (Freeze)
				{
					_anim.speed = 0f;
				}
			}
			else
			{
				AnalyzeNormalizedTimeDistribution();
			}
		}

		protected override void OnTimelineTick()
		{
			if (_anim == null || StateLengthToPlay == 0)
			{
				return;
			}
			float speed = Speed.Evaluate(base.NormalizedTime);
			if (!base.IsForwarding)
			{
				if (!_statePlayed)
				{
					PlayStateBasedOnCurrentTime();
					_statePlayed = true;
				}
				AnimatorStateInfo currentAnimatorStateInfo = _anim.GetCurrentAnimatorStateInfo(StateLayer);
				if (Loop)
				{
					if (!currentAnimatorStateInfo.IsName(StateName) || currentAnimatorStateInfo.normalizedTime <= StateStartNormalizedTime || currentAnimatorStateInfo.normalizedTime >= StateEndNormalizedTime)
					{
						PlayStateBasedOnCurrentTime();
					}
				}
				else if (Freeze && currentAnimatorStateInfo.IsName(StateName) && currentAnimatorStateInfo.normalizedTime >= StateEndNormalizedTime)
				{
					speed = 0f;
				}
			}
			_anim.speed = speed;
		}

		protected override void OnTimelineLeave()
		{
			if (!(_anim == null) && Freeze)
			{
				_anim.speed = 0f;
			}
		}

		protected override BscTimelineData OnSerialize()
		{
			BscAnimationTimelineData bscAnimationTimelineData = ScriptableObject.CreateInstance<BscAnimationTimelineData>();
			bscAnimationTimelineData.StateLayer = StateLayer;
			bscAnimationTimelineData.StateName = StateName;
			bscAnimationTimelineData.StateLength = StateLength;
			bscAnimationTimelineData.StateStartFrame = StateStartFrame;
			bscAnimationTimelineData.StateEndFrame = StateEndFrame;
			bscAnimationTimelineData.Loop = Loop;
			bscAnimationTimelineData.FadeDuration = FadeDuration;
			bscAnimationTimelineData.Speed = BscUtil.CopyAnimationCurve(Speed);
			bscAnimationTimelineData.Freeze = Freeze;
			return bscAnimationTimelineData;
		}

		private void AnalyzeNormalizedTimeDistribution()
		{
			_stateNormalizedTimeLookup = new List<float>();
			float num = 0f;
			for (int i = 0; i <= base.NumFrames; i++)
			{
				num += Speed.Evaluate(BscUtil.FrameToTime(i));
				float item = num / (float)StateLengthToPlay;
				_stateNormalizedTimeLookup.Add(item);
			}
		}

		private void PlayStateBasedOnCurrentTime()
		{
			float num = _stateNormalizedTimeLookup[BscUtil.TimeToFrame(base.Time)];
			num = ((!Loop) ? Mathf.Clamp01(num) : (num % 1f));
			num = GetStateNormalizedTime((int)(num * (float)StateLengthToPlay) + StateStartFrame);
			_anim.CrossFade(StateName, BscUtil.FrameToTime(FadeDuration), StateLayer, num);
		}

		private float GetStateNormalizedTime(int frame)
		{
			return (float)frame / (float)StateLength;
		}
	}
}
