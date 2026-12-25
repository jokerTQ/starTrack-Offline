using UnityEngine;

namespace Game.Common.Effect.ImageEffects
{
	[ExecuteInEditMode]
	public class CameraScreenshot : MonoBehaviour
	{
		public const int PRESET = 0;

		public GameObject cameraObject;

		public LayerMask cameraCullingMask;

		private Camera _camFx;

		private void Awake()
		{
			if (base.gameObject.transform.Find("cameraFX") == null)
			{
				cameraObject = new GameObject("cameraFX");
				cameraObject.transform.parent = base.camera.transform;
				_camFx = cameraObject.AddComponent<Camera>();
				_camFx.CopyFrom(base.camera);
				_camFx.fieldOfView = base.camera.fieldOfView;
				_camFx.depthTextureMode |= DepthTextureMode.DepthNormals;
				_camFx.enabled = false;
			}
			else
			{
				cameraObject = base.gameObject.transform.Find("cameraFX").gameObject;
				_camFx = cameraObject.GetComponent<Camera>();
				_camFx.CopyFrom(base.camera);
				_camFx.fieldOfView = base.camera.fieldOfView;
				_camFx.depthTextureMode |= DepthTextureMode.DepthNormals;
				_camFx.enabled = false;
			}
		}

		public void ScreenRenderTexture(RenderTexture GetTextureSpace, Color backgroundColor, CameraClearFlags clearFlags, int cullingMask = 0)
		{
			if (!(GetTextureSpace == null))
			{
				GetTextureSpace.Release();
				SetCameraCullingMask(cullingMask);
				_camFx.clearFlags = clearFlags;
				_camFx.backgroundColor = backgroundColor;
				_camFx.renderingPath = base.camera.renderingPath;
				_camFx.fieldOfView = base.camera.fieldOfView;
				_camFx.targetTexture = GetTextureSpace;
				_camFx.Render();
			}
		}

		public void ScreenRenderTextureDepthNormal(RenderTexture GetTextureSpace, int cullingMask = 0)
		{
			if (!(GetTextureSpace == null))
			{
				SetCameraCullingMask(cullingMask);
				_camFx.clearFlags = CameraClearFlags.Depth;
				_camFx.renderingPath = RenderingPath.Forward;
				_camFx.fieldOfView = base.camera.fieldOfView;
				_camFx.targetTexture = GetTextureSpace;
				_camFx.camera.RenderWithShader(Shader.Find("Hidden/Camera-DepthNormalTexture"), null);
			}
		}

		public void SetCameraCullingMask(int cullingMask)
		{
			if (cullingMask != 0)
			{
				_camFx.cullingMask = cullingMask;
			}
			else
			{
				_camFx.cullingMask = cameraCullingMask;
			}
		}
	}
}
