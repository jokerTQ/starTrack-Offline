using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscAudioTimelineData : BscTimelineData
	{
		[SerializeField]
		[NonEditableField]
		private int _clipStartFrame;

		[NonEditableField]
		[SerializeField]
		private int _clipEndFrame;

		[SerializeField]
		[NonEditableField]
		private bool _loop;

		[SerializeField]
		[NonEditableField]
		private AnimationCurve _volume;

		[NonEditableField]
		[SerializeField]
		private AnimationCurve _volumeOverall;

		[SerializeField]
		[NonEditableField]
		private AnimationCurve _pitch;

		[NonEditableField]
		[SerializeField]
		private AnimationCurve _pitchOverall;

		public int ClipStartFrame
		{
			get
			{
				return _clipStartFrame;
			}
			set
			{
				_clipStartFrame = value;
			}
		}

		public int ClipEndFrame
		{
			get
			{
				return _clipEndFrame;
			}
			set
			{
				_clipEndFrame = value;
			}
		}

		public bool Loop
		{
			get
			{
				return _loop;
			}
			set
			{
				_loop = value;
			}
		}

		public AnimationCurve Volume
		{
			get
			{
				return _volume;
			}
			set
			{
				_volume = value;
			}
		}

		public AnimationCurve VolumeOverall
		{
			get
			{
				return _volumeOverall;
			}
			set
			{
				_volumeOverall = value;
			}
		}

		public AnimationCurve Pitch
		{
			get
			{
				return _pitch;
			}
			set
			{
				_pitch = value;
			}
		}

		public AnimationCurve PitchOverall
		{
			get
			{
				return _pitchOverall;
			}
			set
			{
				_pitchOverall = value;
			}
		}

		protected override BscTimeline OnDeserialize()
		{
			return new BscAudioTimeline(this);
		}
	}
}
