using System;
using UnityEngine;

namespace Game.Camping
{
	[Serializable]
	public class CampingSingleNPC
	{
		public Vector3 pos = Vector3.zero;

		public Vector3 fwd = Vector3.zero;

		[HideInInspector]
		public Transform anchor;
	}
}
