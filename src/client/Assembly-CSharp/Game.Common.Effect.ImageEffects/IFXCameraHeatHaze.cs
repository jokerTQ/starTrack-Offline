using System.Collections.Generic;
using Game.Common.Material;
using UnityEngine;

namespace Game.Common.Effect.ImageEffects
{
	public class IFXCameraHeatHaze : IFXBase
	{
		public class HeatHazeObj
		{
			public int number;

			public GameObject gameObj;

			public HeatHazeObj()
			{
				number = 0;
				gameObj = null;
			}
		}

		public float affecth = 1f;

		private RenderTexture _tTempRT1;

		private int _layers;

		private Color _cameraBackground = new Color(0.5f, 0.5f, 1f, 1f);

		private HeatHazeHelper _heatHazeMH;

		private CameraScreenshot _camera;

		public int _manageCount;

		public List<HeatHazeObj> _heatHazeObj = new List<HeatHazeObj>();

		public override int DefaultRenderImageQueue => 200;

		public override string DefaultRenderImageName => "Heat Haze";

		protected override void OnImageFXAwake()
		{
			_camera = GetComponent(typeof(CameraScreenshot)) as CameraScreenshot;
			if (_camera == null)
			{
				_camera = base.gameObject.AddComponent<CameraScreenshot>();
			}
			_tTempRT1 = RenderTexture.GetTemporary(Screen.width / 2, Screen.height / 2, 0);
			RenderTexture.active = base.camera.targetTexture;
			UnityEngine.Material mat = new UnityEngine.Material(Shader.Find("Image FX/Haze Haze"));
			_heatHazeMH = new HeatHazeHelper(mat);
			_heatHazeMH.NormalTexture = _tTempRT1;
			_heatHazeMH.Affecth = affecth;
			_layers = 16384;
			int cullingMask = base.camera.cullingMask;
			cullingMask -= _layers;
			base.camera.cullingMask = cullingMask;
			base.enabled = false;
		}

		protected override void OnImageFXEnable()
		{
			_camera.ScreenRenderTexture(_tTempRT1, _cameraBackground, CameraClearFlags.Color, _layers);
		}

		private void OnDestroy()
		{
			if (_tTempRT1 != null)
			{
				RenderTexture.ReleaseTemporary(_tTempRT1);
			}
			if (_heatHazeMH != null)
			{
				_heatHazeMH.Dispose();
			}
			_heatHazeMH = null;
		}

		private void LateUpdate()
		{
			_camera.ScreenRenderTexture(_tTempRT1, _cameraBackground, CameraClearFlags.Color, _layers);
		}

		public override void OnImageFXRenderImage(RenderTexture source, RenderTexture destination)
		{
			if (_heatHazeMH != null)
			{
				Graphics.Blit(source, destination, _heatHazeMH.Material);
			}
			else
			{
				Graphics.Blit(source, destination);
			}
		}

		public void DamageHeatHazeObject(int number)
		{
			for (int i = 0; i < _heatHazeObj.Count; i++)
			{
				if (_heatHazeObj[i].number == number)
				{
					_heatHazeObj.RemoveAt(i);
					break;
				}
			}
			if (_heatHazeObj.Count == 0 && this != null)
			{
				base.enabled = false;
			}
		}
	}
}
