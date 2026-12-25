using System;
using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Common;
using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public class BscTimelineData : ScriptableObject, IBscDataDeserializable<BscTimeline>
	{
		[NonEditableField]
		[SerializeField]
		private string _description = string.Empty;

		[NonEditableField]
		[SerializeField]
		private bool _enabled;

		[SerializeField]
		[NonEditableField]
		private int _firstFrame;

		[NonEditableField]
		[SerializeField]
		private int _numFrames;

		[SerializeField]
		[NonEditableField]
		private bool _autoRollback;

		[SerializeField]
		[NonEditableField]
		private bool _concurrency;

		public string Description
		{
			get
			{
				return _description;
			}
			set
			{
				_description = value;
			}
		}

		public bool Enabled
		{
			get
			{
				return _enabled;
			}
			set
			{
				_enabled = value;
			}
		}

		public int FirstFrame
		{
			get
			{
				return _firstFrame;
			}
			set
			{
				_firstFrame = value;
			}
		}

		public int NumFrames
		{
			get
			{
				return _numFrames;
			}
			set
			{
				_numFrames = value;
			}
		}

		public bool AutoRollback
		{
			get
			{
				return _autoRollback;
			}
			set
			{
				_autoRollback = value;
			}
		}

		public bool Concurrency
		{
			get
			{
				return _concurrency;
			}
			set
			{
				_concurrency = value;
			}
		}

		public virtual IList<BscTransformTargetData> GetTransformTargets()
		{
			return new BscTransformTargetData[0];
		}

		public BscTimeline Deserialize()
		{
			return OnDeserialize();
		}

		protected virtual BscTimeline OnDeserialize()
		{
			throw new NotImplementedException();
		}
	}
}
