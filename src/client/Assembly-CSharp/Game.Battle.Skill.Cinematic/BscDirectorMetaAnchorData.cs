using System;
using Game.Battle.Skill.Cinematic.Common;
using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic
{
	[Serializable]
	public sealed class BscDirectorMetaAnchorData : IBscDataDeserializable<BscDirectorMetaAnchor>
	{
		[NonEditableField]
		[SerializeField]
		private string _resPath = string.Empty;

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

		public BscDirectorMetaAnchor Deserialize()
		{
			return new BscDirectorMetaAnchor(this);
		}
	}
}
