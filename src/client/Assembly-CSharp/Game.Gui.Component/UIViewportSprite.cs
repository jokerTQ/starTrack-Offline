using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.Component
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(UISprite))]
	public class UIViewportSprite : MonoBehaviour
	{
		[SerializeField]
		private float _viewSize = 1f;

		[SerializeField]
		private LayerMask _mask;

		[HideInInspector]
		[SerializeField]
		private Camera _renderCamera;

		private bool _isDestroy;

		private UISprite _sprite;

		private List<Material> _mtGenedMatList;

		private RenderTexture _renderTexture;

		private Texture2D _spriteTexture;

		private UISprite Sprite
		{
			get
			{
				if (!_sprite)
				{
					_sprite = GetComponent<UISprite>();
				}
				if (!_sprite.atlas)
				{
					_sprite.atlas = base.gameObject.AddComponent<UIAtlas>();
					_sprite.atlas.spriteList.Add(new UISpriteData());
				}
				if (!_sprite.atlas.spriteMaterial)
				{
					_sprite.atlas.spriteMaterial = new Material(Shader.Find("Unlit/Transparent Colored Clip"));
					if (_mtGenedMatList == null)
					{
						_mtGenedMatList = new List<Material>();
					}
					_mtGenedMatList.Add(_sprite.atlas.spriteMaterial);
				}
				return _sprite;
			}
		}

		private int Width => Sprite.width;

		private int Height => Sprite.height;

		private RenderTexture RenderTexture
		{
			get
			{
				if ((bool)_renderTexture && (_renderTexture.width != Width || _renderTexture.height != Height))
				{
					RenderTexture.ReleaseTemporary(_renderTexture);
					_renderTexture = null;
				}
				if (!_renderTexture)
				{
					_renderTexture = RenderTexture.GetTemporary(Width, Height, 16, RenderTextureFormat.ARGB32);
					_renderTexture.useMipMap = false;
					_renderTexture.name = "UJUIViewportSprite_" + RenderCamera.name;
				}
				if (RenderCamera.targetTexture != _renderTexture)
				{
					RenderCamera.targetTexture = _renderTexture;
				}
				return _renderTexture;
			}
		}

		private Texture2D SpriteTexture
		{
			get
			{
				bool flag = false;
				if (!_spriteTexture)
				{
					_spriteTexture = new Texture2D(Width, Height, TextureFormat.RGB24, mipmap: false);
					flag = true;
				}
				else if (_spriteTexture.width != Width || _spriteTexture.height != Height)
				{
					_spriteTexture.Resize(Width, Height);
					flag = true;
				}
				if (flag && Sprite.GetAtlasSprite() != null)
				{
					Sprite.GetAtlasSprite().x = 1;
					Sprite.GetAtlasSprite().y = 1;
					Sprite.GetAtlasSprite().width = Width - 2;
					Sprite.GetAtlasSprite().height = Height - 2;
				}
				return _spriteTexture;
			}
		}

		public LayerMask Mask
		{
			get
			{
				return _mask;
			}
			set
			{
				_mask = value;
			}
		}

		public Camera RenderCamera
		{
			get
			{
				if (!_renderCamera && !_isDestroy)
				{
					GameObject gameObject = new GameObject($"{base.gameObject.name}_RenderCamera");
					_renderCamera = gameObject.AddComponent<Camera>();
					_renderCamera.enabled = false;
				}
				if ((bool)_renderCamera)
				{
					_renderCamera.cullingMask = Mask;
					_renderCamera.farClipPlane = 100f;
					_renderCamera.clearFlags = CameraClearFlags.Color;
					_renderCamera.orthographic = true;
					_renderCamera.orthographicSize = ViewSize;
				}
				return _renderCamera;
			}
		}

		public float ViewSize
		{
			get
			{
				return _viewSize;
			}
			set
			{
				_viewSize = value;
			}
		}

		private void Start()
		{
			SetRender(Sprite.atlas);
		}

		private void Update()
		{
			SetRender(Sprite.atlas);
		}

		private void OnDestroy()
		{
			_isDestroy = true;
			if (_mtGenedMatList != null && _mtGenedMatList.Count > 0)
			{
				for (int num = _mtGenedMatList.Count - 1; num > 0; num--)
				{
					Object.DestroyImmediate(_mtGenedMatList[num]);
					_mtGenedMatList[num] = null;
				}
				_mtGenedMatList.Clear();
			}
			_mtGenedMatList = null;
			if ((bool)_renderCamera && (bool)_renderCamera.gameObject)
			{
				Object.DestroyImmediate(_renderCamera.gameObject);
			}
			if ((bool)_renderTexture)
			{
				RenderTexture.ReleaseTemporary(_renderTexture);
			}
			_renderTexture = null;
			_spriteTexture = null;
		}

		private void SetRender(UIAtlas atlas)
		{
			if ((bool)atlas)
			{
				SetRender(atlas.spriteMaterial);
			}
		}

		private void SetRender(Material mat)
		{
			if ((bool)mat && (bool)RenderCamera && (bool)SpriteTexture)
			{
				RenderCamera.Render();
				RenderTexture.active = RenderTexture;
				SpriteTexture.ReadPixels(new Rect(0f, 0f, Width, Height), 0, 0);
				SpriteTexture.Apply();
				mat.mainTexture = SpriteTexture;
				mat.SetColor("_ColorClip", RenderCamera.backgroundColor);
			}
		}
	}
}
