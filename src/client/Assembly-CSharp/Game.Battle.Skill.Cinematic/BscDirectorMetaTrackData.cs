using System;
using Game.Battle.Skill.Cinematic.Common;
using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic
{
	[Serializable]
	public sealed class BscDirectorMetaTrackData : IBscDataDeserializable<BscDirectorMetaTrack>
	{
		[SerializeField]
		[NonEditableField]
		private BscTrackKind _kind;

		[SerializeField]
		[NonEditableField]
		private BscTrackKind _multiplicity;

		[NonEditableField]
		[SerializeField]
		private int _incrementalDelay;

		[NonEditableField]
		[SerializeField]
		private int _index;

		[SerializeField]
		[NonEditableField]
		private string[] _resPaths = new string[0];

		public BscTrackKind Kind
		{
			get
			{
				return _kind;
			}
			set
			{
				_kind = value;
			}
		}

		public BscTrackKind Multiplicity
		{
			get
			{
				return _multiplicity;
			}
			set
			{
				_multiplicity = value;
			}
		}

		public int IncrementalDelay
		{
			get
			{
				return _incrementalDelay;
			}
			set
			{
				_incrementalDelay = value;
			}
		}

		public int Index
		{
			get
			{
				return _index;
			}
			set
			{
				_index = value;
			}
		}

		public string[] ResPaths
		{
			get
			{
				return _resPaths;
			}
			set
			{
				_resPaths = value;
			}
		}

		public BscDirectorMetaTrack Deserialize()
		{
			return new BscDirectorMetaTrack(this);
		}
	}
}
