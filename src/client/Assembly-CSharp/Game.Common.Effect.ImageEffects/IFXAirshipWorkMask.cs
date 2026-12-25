using System;
using System.Collections.Generic;
using Game.Common.Material;
using MovementEffects;
using UnityEngine;

namespace Game.Common.Effect.ImageEffects
{
	public class IFXAirshipWorkMask : IFXBase
	{
		public Color MaskColor = new Color(0.5f, 0.5f, 0.5f);

		[Range(8E-07f, 1E-05f)]
		public float FromRange = 2E-06f;

		public float FromVisibility = 1f;

		[Range(8E-07f, 1E-05f)]
		public float toRange = 1E-06f;

		public float toVisibility = 0.8f;

		public bool loop = true;

		public float loopTime = 1f;

		public float startTime = 1f;

		public AnimationCurve timeCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

		private float _range;

		private float _visibility;

		private float _loopTime;

		private float _startTime;

		private UnityEngine.Material _matCutSilhouette;

		private VisibilityHelper _visibilityMH;

		private BlurPileUpHelper _blurPileUpMH;

		private CameraScreenshot _cameraFX;

		private Vector3 _trCamLastPos = Vector3.zero;

		private RenderTexture _blurRT1;

		private RenderTexture _blurRT2;

		public override int DefaultRenderImageQueue => 101;

		public override string DefaultRenderImageName => "Airship Work Mask";

		public Action DoHideEnd { get; set; }

		private void OnDestroy()
		{
			if ((bool)_matCutSilhouette)
			{
				UnityEngine.Object.DestroyImmediate(_matCutSilhouette);
			}
			if (_visibilityMH != null)
			{
				_visibilityMH.Dispose();
			}
			_visibilityMH = null;
			if (_blurPileUpMH != null)
			{
				_blurPileUpMH.Dispose();
			}
			_blurPileUpMH = null;
		}

		public void Show()
		{
			base.enabled = true;
			_startTime = 0f;
			Timing.RunCoroutine(StartAction(forward: true));
		}

		public void Hide(Action doHideEnd = null)
		{
			DoHideEnd = doHideEnd;
			_startTime = 0f;
			Timing.RunCoroutine(StartAction(forward: false));
		}

		protected override void OnImageFXAwake()
		{
			_cameraFX = GetComponent(typeof(CameraScreenshot)) as CameraScreenshot;
			if (_cameraFX == null)
			{
				_cameraFX = base.gameObject.AddComponent<CameraScreenshot>();
			}
			_matCutSilhouette = new UnityEngine.Material(Shader.Find("Image FX/Cut Silhouette"));
			_visibilityMH = new VisibilityHelper(new UnityEngine.Material(Shader.Find("Image FX/Visibility")));
			_blurPileUpMH = new BlurPileUpHelper(new UnityEngine.Material(Shader.Find("Image FX/Blur/Pile Up Blur")));
			_range = Mathf.Lerp(FromRange, toRange, 0.5f);
			_visibility = Mathf.Lerp(FromVisibility, toVisibility, 0.5f);
			_visibilityMH.Alpha = 1f;
		}

		protected override void OnImageFXEnable()
		{
			_trCamLastPos = Vector3.zero;
			_blurRT1 = RenderTexture.GetTemporary(Screen.width / 2, Screen.height / 2);
			_blurRT2 = RenderTexture.GetTemporary(Screen.width / 2, Screen.height / 2);
		}

		protected override void OnImageFXDisable()
		{
			RenderTexture.ReleaseTemporary(_blurRT1);
			RenderTexture.ReleaseTemporary(_blurRT2);
		}

		public override void OnImageFXRenderImage(RenderTexture source, RenderTexture destination)
		{
			if (!_trCamLastPos.Equals(base.transform.localPosition))
			{
				_trCamLastPos = base.transform.localPosition;
				HndFXRndImage(source, destination);
			}
			if (destination != null)
			{
				destination.DiscardContents();
			}
			Graphics.Blit(source, destination, _visibilityMH.Material);
		}

		private void HndFXRndImage(RenderTexture source, RenderTexture destination)
		{
			if (_blurPileUpMH != null)
			{
				LoopAction();
				_blurRT2.DiscardContents();
				_cameraFX.ScreenRenderTexture(_blurRT2, new Color(0f, 0f, 0f, 0f), CameraClearFlags.Skybox, 1);
				_blurRT1.DiscardContents();
				Graphics.Blit(_blurRT2, _blurRT1, _matCutSilhouette);
				_blurPileUpMH.BeforeTexture = _blurRT1;
				for (int i = 0; i < 4; i++)
				{
					_blurPileUpMH.MainTextureOffset = new Vector2((float)(i * Screen.width) * _range, (float)(i * Screen.height) * _range);
					_blurRT2.DiscardContents();
					Graphics.Blit(_blurRT1, _blurRT2, _blurPileUpMH.Material);
					_blurRT1.DiscardContents();
					Graphics.Blit(_blurRT2, _blurRT1, _blurPileUpMH.Material);
				}
				_visibilityMH.Color = new Color(MaskColor.r, MaskColor.g, MaskColor.b, _visibility);
				_visibilityMH.BeforeTexture = _blurRT1;
			}
		}

		private void LoopAction()
		{
			if (loop)
			{
				_loopTime += Time.deltaTime;
				if (_loopTime > loopTime)
				{
					_loopTime -= loopTime;
				}
				float t = timeCurve.Evaluate(_loopTime / loopTime);
				_range = Mathf.Lerp(FromRange, toRange, t);
				_visibility = Mathf.Lerp(FromVisibility, toVisibility, t);
			}
		}

		private IEnumerator<float> StartAction(bool forward)
		{
			while (StartProcess(forward))
			{
				yield return Timing.WaitForOneFrame;
			}
			if (!forward)
			{
				if (DoHideEnd != null)
				{
					DoHideEnd();
				}
				base.enabled = false;
			}
		}

		private bool StartProcess(bool forward)
		{
			_startTime += Time.deltaTime;
			float num = Mathf.Lerp(0f, 1f, _startTime / startTime);
			if (_startTime < startTime)
			{
				if (forward)
				{
					_visibilityMH.Alpha = 1f - num;
				}
				else
				{
					_visibilityMH.Alpha = num;
				}
				return true;
			}
			return false;
		}
	}
}
