using UnityEngine;

namespace Game.Common.Cameras
{
	public class CameraStateBase<T>
	{
		[SerializeField]
		private T _state;

		[SerializeField]
		private CameraData _data;

		public T ID => _state;

		public bool IsFreedom => _data.Isfreedom;

		public bool AllowZoom => _data.allowZoom;

		public float Distance
		{
			get
			{
				return _data.distance;
			}
			set
			{
				_data.distance = value;
			}
		}

		public float ZoomInLimit => _data.zoomInLimit;

		public float ZoomOutLimit => _data.zoomOutLimit;

		public float ZoomSpeed => _data.zoomSpeed;

		public float TuneSpeed => _data.tuneSpeed;

		public float VertAng
		{
			get
			{
				return _data.vertAng;
			}
			set
			{
				_data.vertAng = value;
			}
		}

		public float HorzAng
		{
			get
			{
				return _data.horzAng;
			}
			set
			{
				_data.horzAng = value;
			}
		}

		public float FOV => _data.fOV;

		public EnTween EnMove => _data.enMove;

		public float Speed => _data.moveSpeed;
	}
}
