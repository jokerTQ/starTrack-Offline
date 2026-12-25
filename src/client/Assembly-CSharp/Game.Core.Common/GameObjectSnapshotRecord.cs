using System;
using UnityEngine;

namespace Game.Core.Common
{
	[Serializable]
	public class GameObjectSnapshotRecord
	{
		[SerializeField]
		[NonEditableField]
		public string uid;

		[NonEditableField]
		[SerializeField]
		public bool activeFlag;

		[SerializeField]
		[NonEditableField]
		public Vector3 localPosition;

		[SerializeField]
		[NonEditableField]
		public Vector3 localRotation;

		[SerializeField]
		[NonEditableField]
		public Vector3 localScale;
	}
}
