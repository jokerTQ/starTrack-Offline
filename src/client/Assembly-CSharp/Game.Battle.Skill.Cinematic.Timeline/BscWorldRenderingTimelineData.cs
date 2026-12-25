using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscWorldRenderingTimelineData : BscTimelineData
	{
		[SerializeField]
		[NonEditableField]
		private bool _fog;

		[NonEditableField]
		[SerializeField]
		private Color _fogColor;

		[SerializeField]
		[NonEditableField]
		private FogMode _fogMode;

		[SerializeField]
		[NonEditableField]
		private float _fogStartDistance;

		[NonEditableField]
		[SerializeField]
		private float _fogEndDistance;

		[NonEditableField]
		[SerializeField]
		private AnimationCurve _fogDensity;

		public bool Fog
		{
			get
			{
				return _fog;
			}
			set
			{
				_fog = value;
			}
		}

		public Color FogColor
		{
			get
			{
				return _fogColor;
			}
			set
			{
				_fogColor = value;
			}
		}

		public FogMode FogMode
		{
			get
			{
				return _fogMode;
			}
			set
			{
				_fogMode = value;
			}
		}

		public float FogStartDistance
		{
			get
			{
				return _fogStartDistance;
			}
			set
			{
				_fogStartDistance = value;
			}
		}

		public float FogEndDistance
		{
			get
			{
				return _fogEndDistance;
			}
			set
			{
				_fogEndDistance = value;
			}
		}

		public AnimationCurve FogDensity
		{
			get
			{
				return _fogDensity;
			}
			set
			{
				_fogDensity = value;
			}
		}

		protected override BscTimeline OnDeserialize()
		{
			return new BscWorldRenderingTimeline(this);
		}
	}
}
