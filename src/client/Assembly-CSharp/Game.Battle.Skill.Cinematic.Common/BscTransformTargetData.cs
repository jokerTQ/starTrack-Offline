using System;
using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Common
{
	[Serializable]
	public sealed class BscTransformTargetData : IBscDataDeserializable<BscTransformTarget>
	{
		[SerializeField]
		[NonEditableField]
		private string _targetUid = string.Empty;

		[SerializeField]
		[NonEditableField]
		private bool _targetHp;

		[SerializeField]
		[NonEditableField]
		private string _targetHpName = string.Empty;

		[NonEditableField]
		[SerializeField]
		private Vector3 _targetOffset;

		[NonEditableField]
		[SerializeField]
		private bool _globalOffset;

		[NonEditableField]
		[SerializeField]
		private bool _sphericalOffset;

		public string TargetUid
		{
			get
			{
				return _targetUid;
			}
			set
			{
				_targetUid = value;
			}
		}

		public bool TargetHp
		{
			get
			{
				return _targetHp;
			}
			set
			{
				_targetHp = value;
			}
		}

		public string TargetHpName
		{
			get
			{
				return _targetHpName;
			}
			set
			{
				_targetHpName = value;
			}
		}

		public Vector3 TargetOffset
		{
			get
			{
				return _targetOffset;
			}
			set
			{
				_targetOffset = value;
			}
		}

		public bool GlobalOffset
		{
			get
			{
				return _globalOffset;
			}
			set
			{
				_globalOffset = value;
			}
		}

		public bool SphericalOffset
		{
			get
			{
				return _sphericalOffset;
			}
			set
			{
				_sphericalOffset = value;
			}
		}

		public BscTransformTarget Deserialize()
		{
			return new BscTransformTarget(this);
		}
	}
}
