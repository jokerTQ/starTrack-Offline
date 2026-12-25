using System;
using UnityEngine;

namespace Game.Common.Cameras
{
	[Serializable]
	public class CameraData
	{
		public bool Isfreedom;

		public bool allowZoom;

		[Range(5f, 30f)]
		public float tuneSpeed = 5f;

		public float distance = 7f;

		public float zoomInLimit = 7f;

		public float zoomOutLimit = 7f;

		public float zoomSpeed = 1.5f;

		public float vertAng = -5f;

		public float horzAng = -45f;

		public float fOV = 50f;

		public EnTween enMove;

		[Range(5f, 30f)]
		public float moveSpeed = 5f;
	}
}
