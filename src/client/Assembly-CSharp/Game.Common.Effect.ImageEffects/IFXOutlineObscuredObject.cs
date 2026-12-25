using System;
using System.Collections.Generic;
using Game.Common.Material;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Common.Effect.ImageEffects
{
	[Serializable]
	[ExecuteInEditMode]
	public class IFXOutlineObscuredObject : IFXBase
	{
		[SerializeField]
		private int prevCount;

		[SerializeField]
		private int outlineCount = 1;

		public List<OutlineData> outlineData = new List<OutlineData>();

		private RenderTexture _mainDepthRT;

		private RenderTexture _actorDepthRT;

		private RenderTexture _ObjectDepthRT;

		private UnityEngine.Material _silhouetteM;

		private OutlineObscuredObjectHelper _promtptMH;

		private BlurPileUpHelper _blurPileUpMH;

		private CameraScreenshot _cameraScript;

		public override int DefaultRenderImageQueue => 100;

		public override string DefaultRenderImageName => "Outline Obscured Object";

		public int OutlineCount
		{
			get
			{
				return outlineCount;
			}
			set
			{
				ChangeListData();
				outlineCount = value;
			}
		}

		public void UpdateRenderTexture()
		{
			if (_mainDepthRT != null)
			{
				RenderTexture.ReleaseTemporary(_mainDepthRT);
			}
			if (_actorDepthRT != null)
			{
				RenderTexture.ReleaseTemporary(_actorDepthRT);
			}
			if (_ObjectDepthRT != null)
			{
				RenderTexture.ReleaseTemporary(_ObjectDepthRT);
			}
			_mainDepthRT = RenderTexture.GetTemporary(Screen.width, Screen.height, 24);
			_actorDepthRT = RenderTexture.GetTemporary(Screen.width, Screen.height, 24);
			_ObjectDepthRT = RenderTexture.GetTemporary(Screen.width, Screen.height, 24);
			_promtptMH.MainDepthTexture = _mainDepthRT;
			_promtptMH.ActorDepthTexture = _actorDepthRT;
			_promtptMH.ObjectDepthTexture = _ObjectDepthRT;
		}

		private void Start()
		{
			_cameraScript = base.gameObject.GetOrAddComponent<CameraScreenshot>();
			RenderTexture.active = base.camera.targetTexture;
			_promtptMH = new OutlineObscuredObjectHelper(new UnityEngine.Material(Shader.Find("Image FX/Outline Obscured Object")));
			_blurPileUpMH = new BlurPileUpHelper(new UnityEngine.Material(Shader.Find("Image FX/Blur/Pile Up Blur")));
			_silhouetteM = new UnityEngine.Material(Shader.Find("Image FX/Blur/Depth Paper Cut Back Silhouette"));
			UpdateRenderTexture();
			if (!SystemInfo.supportsImageEffects)
			{
				base.enabled = false;
			}
		}

		private void OnEnable()
		{
			ChangeListData();
		}

		private void OnDestroy()
		{
			if (_mainDepthRT != null)
			{
				RenderTexture.ReleaseTemporary(_mainDepthRT);
			}
			if (_actorDepthRT != null)
			{
				RenderTexture.ReleaseTemporary(_actorDepthRT);
			}
			if (_ObjectDepthRT != null)
			{
				RenderTexture.ReleaseTemporary(_ObjectDepthRT);
			}
			if ((bool)_silhouetteM)
			{
				UnityEngine.Object.DestroyImmediate(_silhouetteM);
			}
			_silhouetteM = null;
			if (_promtptMH != null)
			{
				_promtptMH.Dispose();
			}
			_promtptMH = null;
			if (_blurPileUpMH != null)
			{
				_blurPileUpMH.Dispose();
			}
			_blurPileUpMH = null;
		}

		public override void OnImageFXRenderImage(RenderTexture source, RenderTexture destination)
		{
			if (_blurPileUpMH != null)
			{
				ScreenRenderTextureDepth(_mainDepthRT, base.camera.cullingMask);
				int width = source.width;
				int height = source.height;
				float num = (float)source.width * 0.005f;
				float num2 = (float)source.height * 0.005f;
				for (int i = 0; i < outlineData.Count; i++)
				{
					if (outlineData[i].blurCount > 0)
					{
						if (outlineData[i].useDirectOutline)
						{
							_promtptMH.MainDepthTexture = null;
						}
						else
						{
							_promtptMH.MainDepthTexture = _mainDepthRT;
						}
						ScreenRenderTextureDepth(_actorDepthRT, outlineData[i].GetObscuredOutlineObjectLayers());
						ScreenRenderTextureDepth(_ObjectDepthRT, outlineData[i].GetOutlineObjectLayers());
						_blurPileUpMH.MainTextureOffset = new Vector2(num / (float)width, num2 / (float)height);
						RenderTexture temporary = RenderTexture.GetTemporary(width / 2, height / 2, 0);
						RenderTexture temporary2 = RenderTexture.GetTemporary(width / 2, height / 2, 0);
						_blurPileUpMH.BeforeTexture = temporary;
						Graphics.Blit(_ObjectDepthRT, temporary, _silhouetteM);
						Graphics.Blit(temporary, temporary, _blurPileUpMH.Material);
						for (int j = 1; j < outlineData[i].blurCount; j++)
						{
							_blurPileUpMH.MainTextureOffset = new Vector2(num * ((float)j + 0.5f) / (float)width, num2 * ((float)j + 0.5f) / (float)height);
							Graphics.Blit(temporary2, temporary, _blurPileUpMH.Material);
						}
						outlineData[i].UpdateStatus();
						_promtptMH.Color = outlineData[i].outlineColor;
						_promtptMH.CutSilhouetteTexture = temporary;
						RenderTexture temporary3 = RenderTexture.GetTemporary(width, height, 0);
						Graphics.Blit(source, temporary3, _promtptMH.Material);
						Graphics.Blit(temporary3, source);
						RenderTexture.ReleaseTemporary(temporary);
						RenderTexture.ReleaseTemporary(temporary2);
						RenderTexture.ReleaseTemporary(temporary3);
					}
				}
				Graphics.Blit(source, destination);
			}
			else
			{
				Graphics.Blit(source, destination);
			}
		}

		private void ScreenRenderTextureDepth(RenderTexture GetTextureSpace, int cullingMask)
		{
			if (_cameraScript.cameraObject != null)
			{
				Camera camera = _cameraScript.cameraObject.camera;
				RenderingPath renderingPath = camera.renderingPath;
				camera.fieldOfView = base.camera.fieldOfView;
				camera.renderingPath = RenderingPath.Forward;
				camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
				camera.cullingMask = cullingMask;
				camera.targetTexture = GetTextureSpace;
				camera.RenderWithShader(Shader.Find("Hidden/Camera-DepthTexture"), null);
				camera.renderingPath = renderingPath;
			}
		}

		private void ChangeListData()
		{
			if (outlineCount != prevCount)
			{
				int num = outlineCount - prevCount;
				if (num > 0)
				{
					AddListData(num);
				}
				else
				{
					num = -num;
					RemoveListData(num);
				}
				prevCount = outlineCount;
			}
		}

		private void AddListData(int i)
		{
			for (int j = 0; j < i; j++)
			{
				outlineData.Add(new OutlineData());
			}
		}

		private void RemoveListData(int i)
		{
			for (int j = 0; j < i; j++)
			{
				outlineData.RemoveAt(outlineData.Count - 1);
			}
		}
	}
}
