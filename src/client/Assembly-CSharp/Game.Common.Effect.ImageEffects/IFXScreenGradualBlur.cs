using Game.Common.Material;
using UnityEngine;

namespace Game.Common.Effect.ImageEffects
{
	public class IFXScreenGradualBlur : IFXBase
	{
		private const int _BLUR_COUNT_MAX = 15;

		private const float _BLUR_GRADUAL_TIME_MAX = 0.1f;

		[Range(0f, 15f)]
		public int blurCount;

		[Range(0f, 0.1f)]
		public float boutGradualTime = 0.04f;

		private int _nowBout;

		private float _nextTime;

		private BlurHelper _blurMH;

		public override int DefaultRenderImageQueue => 2000;

		public override string DefaultRenderImageName => "Gradual Blur";

		public int BlurCount
		{
			get
			{
				return blurCount;
			}
			set
			{
				blurCount = Mathf.Clamp(value, 0, 15);
			}
		}

		public float BoutGradualTime
		{
			get
			{
				return boutGradualTime;
			}
			set
			{
				boutGradualTime = Mathf.Clamp(value, 0f, 0.1f);
			}
		}

		private void Start()
		{
			UnityEngine.Material mat = new UnityEngine.Material(Shader.Find("Image FX/Blur/Blur"));
			_blurMH = new BlurHelper(mat);
			if (!SystemInfo.supportsImageEffects)
			{
				base.enabled = false;
			}
		}

		private void OnDestroy()
		{
			if (_blurMH != null)
			{
				_blurMH.Dispose();
			}
			_blurMH = null;
		}

		private void Update()
		{
			if (BlurCount != _nowBout && _nextTime <= Time.time)
			{
				_nextTime = Time.time + BoutGradualTime;
				if (_nowBout < BlurCount)
				{
					_nowBout++;
				}
				else
				{
					_nowBout--;
				}
			}
		}

		public override void OnImageFXRenderImage(RenderTexture source, RenderTexture destination)
		{
			if (_nowBout > 0)
			{
				int width = source.width;
				int height = source.height;
				_blurMH.MainTextureOffset = new Vector2(1f / (float)width, 1f / (float)height);
				RenderTexture renderTexture = RenderTexture.GetTemporary(width / 2, height / 2, 0);
				Graphics.Blit(source, renderTexture, _blurMH.Material);
				for (int i = 1; i < _nowBout; i++)
				{
					RenderTexture temporary = RenderTexture.GetTemporary(width / 4, height / 4, 0);
					Graphics.Blit(renderTexture, temporary, _blurMH.Material);
					RenderTexture.ReleaseTemporary(renderTexture);
					renderTexture = temporary;
				}
				Graphics.Blit(renderTexture, destination);
				RenderTexture.ReleaseTemporary(renderTexture);
			}
			else
			{
				Graphics.Blit(source, destination);
			}
		}
	}
}
