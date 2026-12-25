using UnityEngine;
using UnityEngine.UI;

namespace RenderHeads.Media.AVProVideo
{
	[AddComponentMenu("AVPro Video/Update Stereo Material", 400)]
	public class UpdateStereoMaterial : MonoBehaviour
	{
		[Header("Stereo camera")]
		public Camera _camera;

		[Header("Rendering elements")]
		public MeshRenderer _renderer;

		public Graphic _uGuiComponent;

		public Material _material;

		[SerializeField]
		private StereoEye _forceEyeMode;

		private static int _cameraPositionId;

		private static int _viewMatrixId;

		private StereoEye _setForceEyeMode;

		public StereoEye ForceEyeMode
		{
			get
			{
				return _forceEyeMode;
			}
			set
			{
				_forceEyeMode = value;
			}
		}

		private void Awake()
		{
			if (_cameraPositionId == 0)
			{
				_cameraPositionId = Shader.PropertyToID("_cameraPosition");
			}
			if (_viewMatrixId == 0)
			{
				_viewMatrixId = Shader.PropertyToID("_ViewMatrix");
			}
			if (_camera == null)
			{
				Debug.LogWarning("[AVProVideo] No camera set for UpdateStereoMaterial component. If you are rendering in stereo then it is recommended to set this.");
			}
		}

		private void SetupMaterial(Material m, Camera camera)
		{
			m.SetVector(_cameraPositionId, camera.transform.position);
			m.SetMatrix(_viewMatrixId, camera.worldToCameraMatrix.transpose);
			if (_forceEyeMode != _setForceEyeMode)
			{
				Helper.SetupStereoEyeModeMaterial(m, _forceEyeMode);
				_setForceEyeMode = _forceEyeMode;
			}
		}

		private void LateUpdate()
		{
			Camera main = _camera;
			if (main == null)
			{
				main = Camera.main;
			}
			if (_renderer == null && _material == null)
			{
				_renderer = base.gameObject.GetComponent<MeshRenderer>();
			}
			if (main != null)
			{
				if (_renderer != null)
				{
					SetupMaterial(_renderer.material, main);
				}
				if (_material != null)
				{
					SetupMaterial(_material, main);
				}
				if (_uGuiComponent != null)
				{
					SetupMaterial(_uGuiComponent.material, main);
				}
			}
		}
	}
}
