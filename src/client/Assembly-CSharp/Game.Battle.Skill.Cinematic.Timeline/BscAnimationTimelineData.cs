using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscAnimationTimelineData : BscTimelineData
	{
		[NonEditableField]
		[SerializeField]
		private int _stateLayer;

		[NonEditableField]
		[SerializeField]
		private string _stateName = string.Empty;

		[SerializeField]
		[NonEditableField]
		private int _stateLength;

		[NonEditableField]
		[SerializeField]
		private int _stateStartFrame;

		[NonEditableField]
		[SerializeField]
		private int _stateEndFrame;

		[SerializeField]
		[NonEditableField]
		private bool _loop;

		[SerializeField]
		[NonEditableField]
		private int _fadeDuration;

		[SerializeField]
		[NonEditableField]
		private AnimationCurve _speed;

		[SerializeField]
		[NonEditableField]
		private bool _freeze;

		public int StateLayer
		{
			get
			{
				return _stateLayer;
			}
			set
			{
				_stateLayer = value;
			}
		}

		public string StateName
		{
			get
			{
				return _stateName;
			}
			set
			{
				_stateName = value;
			}
		}

		public int StateLength
		{
			get
			{
				return _stateLength;
			}
			set
			{
				_stateLength = value;
			}
		}

		public int StateStartFrame
		{
			get
			{
				return _stateStartFrame;
			}
			set
			{
				_stateStartFrame = value;
			}
		}

		public int StateEndFrame
		{
			get
			{
				return _stateEndFrame;
			}
			set
			{
				_stateEndFrame = value;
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

		public int FadeDuration
		{
			get
			{
				return _fadeDuration;
			}
			set
			{
				_fadeDuration = value;
			}
		}

		public AnimationCurve Speed
		{
			get
			{
				return _speed;
			}
			set
			{
				_speed = value;
			}
		}

		public bool Freeze
		{
			get
			{
				return _freeze;
			}
			set
			{
				_freeze = value;
			}
		}

		protected override BscTimeline OnDeserialize()
		{
			return new BscAnimationTimeline(this);
		}
	}
}
