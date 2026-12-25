using System;
using Game.Battle.Skill.Cinematic.Common;
using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic
{
	[Serializable]
	public sealed class BscDirectorMetaTakeData : IBscDataDeserializable<BscDirectorMetaTake>
	{
		[SerializeField]
		[NonEditableField]
		private int _overlapping;

		[NonEditableField]
		[SerializeField]
		private BscTrackKind _multiplicity;

		[NonEditableField]
		[SerializeField]
		private int _incrementalDelay;

		[SerializeField]
		[NonEditableField]
		private string _resPath = string.Empty;

		public int Overlapping
		{
			get
			{
				return _overlapping;
			}
			set
			{
				_overlapping = value;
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

		public string ResPath
		{
			get
			{
				return _resPath;
			}
			set
			{
				_resPath = value;
			}
		}

		public BscDirectorMetaTake Deserialize()
		{
			return new BscDirectorMetaTake(this);
		}
	}
}
