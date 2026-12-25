using Game.Battle.Skill.Cinematic.Util;
using Game.Core.Extension;
using Game.Res.Audio;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscAudioTimeline : BscTimeline
	{
		private AudioSource _audio;

		private float _volumeCap;

		private bool _clipPlayed;

		private float _clipStartTime;

		private float _clipEndTime;

		private float _clipLengthToPlay;

		public override bool AutoRollbackSupport => false;

		public override bool ConcurrencySupport => false;

		public int ClipStartFrame { get; set; }

		public int ClipEndFrame { get; set; }

		public bool Loop { get; set; }

		public AnimationCurve Volume { get; set; }

		public AnimationCurve VolumeOverall { get; set; }

		public AnimationCurve Pitch { get; set; }

		public AnimationCurve PitchOverall { get; set; }

		public BscAudioTimeline(BscAudioTimelineData data = null)
			: base(BscTimelineType.Audio, data)
		{
			_audio = null;
			ClipStartFrame = ((data != null) ? data.ClipStartFrame : 0);
			ClipEndFrame = ((!(data != null)) ? int.MaxValue : data.ClipEndFrame);
			Loop = data != null && data.Loop;
			Volume = ((!(data != null) || data.Volume == null) ? AnimationCurve.Linear(0f, 1f, 1f, 1f) : BscUtil.CopyAnimationCurve(data.Volume));
			VolumeOverall = ((!(data != null) || data.VolumeOverall == null) ? AnimationCurve.Linear(0f, 1f, 1f, 1f) : BscUtil.CopyAnimationCurve(data.VolumeOverall));
			Pitch = ((!(data != null) || data.Pitch == null) ? AnimationCurve.Linear(0f, 1f, 1f, 1f) : BscUtil.CopyAnimationCurve(data.Pitch));
			PitchOverall = ((!(data != null) || data.PitchOverall == null) ? AnimationCurve.Linear(0f, 1f, 1f, 1f) : BscUtil.CopyAnimationCurve(data.PitchOverall));
		}

		public new AudioRes GetAffectedTarget()
		{
			AudioRes audioRes = BscUtil.TryGetComponent<AudioRes>(base.GetAffectedTarget());
			if (audioRes == null)
			{
				Log.Warn("No '{0}' component found at target '{1}'", typeof(AudioRes).Name, base.ParentTrack.AffectedTargetUid);
			}
			return audioRes;
		}

		protected override void OnTimelineReset()
		{
			_audio = null;
			_clipPlayed = false;
		}

		protected override void OnTimelineEnter()
		{
			AudioRes affectedTarget = GetAffectedTarget();
			if (!(affectedTarget == null) && !(affectedTarget.PlayCtrl.DefaultClip == null))
			{
				_audio = affectedTarget.gameObject.GetOrAddComponent<AudioSource>();
				_audio.clip = affectedTarget.PlayCtrl.DefaultClip;
				_audio.volume = affectedTarget.PlayCtrl.Volume;
				_volumeCap = _audio.volume;
				_clipStartTime = Mathf.Clamp(BscUtil.FrameToTime(ClipStartFrame), 0f, _audio.clip.length);
				_clipEndTime = Mathf.Clamp(BscUtil.FrameToTime(ClipEndFrame), _clipStartTime, _audio.clip.length);
				_clipLengthToPlay = _clipEndTime - _clipStartTime;
				_audio.Stop();
			}
		}

		protected override void OnTimelineTick()
		{
			if (_audio == null || _clipLengthToPlay <= 0f || base.IsForwarding)
			{
				return;
			}
			if (!_clipPlayed)
			{
				if (base.Time < _clipLengthToPlay || Loop)
				{
					_audio.time = base.Time % _clipLengthToPlay + _clipStartTime;
					_audio.Play();
				}
				_clipPlayed = true;
			}
			if (_audio.isPlaying)
			{
				AdjustVolumeAndPitch();
			}
			if (_audio.time >= _clipEndTime)
			{
				if (Loop)
				{
					_audio.time = _clipStartTime;
					_audio.Play();
				}
				else
				{
					_audio.Stop();
				}
			}
		}

		protected override void OnTimelineLeave()
		{
			if (!(_audio == null))
			{
				_audio.Stop();
			}
		}

		protected override BscTimelineData OnSerialize()
		{
			BscAudioTimelineData bscAudioTimelineData = ScriptableObject.CreateInstance<BscAudioTimelineData>();
			bscAudioTimelineData.ClipStartFrame = ClipStartFrame;
			bscAudioTimelineData.ClipEndFrame = ClipEndFrame;
			bscAudioTimelineData.Loop = Loop;
			bscAudioTimelineData.Volume = BscUtil.CopyAnimationCurve(Volume);
			bscAudioTimelineData.VolumeOverall = BscUtil.CopyAnimationCurve(VolumeOverall);
			bscAudioTimelineData.Pitch = BscUtil.CopyAnimationCurve(Pitch);
			bscAudioTimelineData.PitchOverall = BscUtil.CopyAnimationCurve(PitchOverall);
			return bscAudioTimelineData;
		}

		private void AdjustVolumeAndPitch()
		{
			float time = _audio.time % _clipLengthToPlay / _clipLengthToPlay;
			float num = Volume.Evaluate(time);
			num *= VolumeOverall.Evaluate(base.NormalizedTime);
			num *= _volumeCap;
			_audio.volume = num;
			float num2 = Pitch.Evaluate(time);
			num2 *= PitchOverall.Evaluate(base.NormalizedTime);
			_audio.pitch = num2;
		}
	}
}
