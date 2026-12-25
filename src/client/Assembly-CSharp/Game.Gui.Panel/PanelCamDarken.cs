using System.Collections.Generic;
using Game.Core.Extension;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelCamDarken : PanelLoadingBase
	{
		private const string _CLIP_NAME = "split";

		[SerializeField]
		private AudioClip _flyOutAudioClip;

		public GameObject darkenBoard;

		private bool _isComplete;

		private Material _mat;

		private RenderTexture _renderTexture;

		private Color _beginColor = new Color(0f, 0f, 0f, 0f);

		private Color _destColor = new Color(0f, 0f, 0f, 1f);

		protected override void OnPanelAwake()
		{
			ResetMaterial();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			if (_renderTexture != null)
			{
				RenderTexture.ReleaseTemporary(_renderTexture);
				_renderTexture = null;
			}
		}

		public override void UpdateProgressBar(float progress)
		{
		}

		public override void DoFlyIn()
		{
			isWaitingFly = true;
			isFlyedIn = false;
			Timing.RunCoroutine(WaitFlyIn());
		}

		private IEnumerator<float> WaitFlyIn()
		{
			if (!base.IsActive)
			{
				SetActive(active: true);
			}
			RenderTex(_mat);
			yield return Timing.WaitForOneFrame;
			Color deltaColor2 = Color.white;
			_mat.SetColor("_Color", deltaColor2);
			float maxTime = 1f;
			float dTime = maxTime;
			while (dTime > 0f)
			{
				dTime -= Time.deltaTime;
				deltaColor2 = Color.Lerp(_beginColor, _destColor, Mathf.Pow(1f - dTime / maxTime, 2f));
				_mat.SetColor("_TintColor", deltaColor2);
				yield return Timing.WaitForOneFrame;
			}
			_mat.SetColor("_Color", _destColor);
			isFlyedIn = true;
			isWaitingFly = true;
			_isComplete = true;
			isFlyedOut = true;
			yield return Timing.WaitForSeconds(1f);
			SetActive(active: false);
			_mat.SetColor("_TintColor", _beginColor);
			_mat.SetTexture("_MainTex", null);
		}

		public override void DoFlyOut()
		{
			isWaitingFly = true;
			isFlyedOut = false;
			PlaySound(_flyOutAudioClip);
			isFlyedOut = true;
			isWaitingFly = true;
			_mat.SetTexture("_MainTex", null);
			SetActive(active: false);
		}

		private IEnumerator<float> WaitFlyOut(Animator animator)
		{
			while (!animator.IsStateFinished("split"))
			{
				yield return Timing.WaitForOneFrame;
			}
			isFlyedOut = true;
			isWaitingFly = true;
			_mat.SetTexture("_MainTex", null);
			SetActive(active: false);
		}

		public override bool RunDone()
		{
			return _isComplete;
		}

		private void ResetMaterial()
		{
			_mat = darkenBoard.renderer.material;
			_mat.SetColor("_TintColor", _beginColor);
		}

		private void RenderTex(Material mat)
		{
			if (_renderTexture != null)
			{
				RenderTexture.ReleaseTemporary(_renderTexture);
				_renderTexture = null;
			}
			Camera main = Camera.main;
			main.clearFlags = CameraClearFlags.Color;
			_renderTexture = RenderTexture.GetTemporary(Screen.width, Screen.height, 16, RenderTextureFormat.ARGB32);
			_renderTexture.useMipMap = false;
			main.targetTexture = _renderTexture;
			main.Render();
			RenderTexture.active = _renderTexture;
			Texture2D texture2D = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, mipmap: false);
			texture2D.ReadPixels(new Rect(0f, 0f, Screen.width, Screen.height), 0, 0);
			texture2D.Apply();
			mat.mainTexture = texture2D;
			RenderTexture.active = null;
			main.targetTexture = null;
		}
	}
}
