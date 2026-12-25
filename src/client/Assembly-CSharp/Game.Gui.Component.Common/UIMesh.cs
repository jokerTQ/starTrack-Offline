using UnityEngine;

namespace Game.Gui.Component.Common
{
	[ExecuteInEditMode]
	public class UIMesh : UITexture
	{
		[HideInInspector]
		[SerializeField]
		private int _selfID;

		[SerializeField]
		[HideInInspector]
		private int _originalID;

		[HideInInspector]
		[SerializeField]
		private Material _originalMaterial;

		[SerializeField]
		[HideInInspector]
		private Material _meshMaterial;

		[SerializeField]
		[HideInInspector]
		private string _shaderColor = "_TintColor";

		[SerializeField]
		private static Texture NGUITexture;

		[SerializeField]
		private static Material NGUIMaterial;

		private static Texture2D _genTexture;

		private static Material _genNMat;

		private Material _genMeshMat;

		private Texture NTexture
		{
			get
			{
				if (NGUITexture == null)
				{
					if (_genTexture == null)
					{
						_genTexture = new Texture2D(2, 2, TextureFormat.RGBA32, mipmap: true);
						Color32[] array = new Color32[4];
						for (int i = 0; i < array.Length; i++)
						{
							ref Color32 reference = ref array[i];
							reference = new Color32(0, 0, 0, 0);
						}
						_genTexture.SetPixels32(array);
						_genTexture.Apply();
					}
					NGUITexture = _genTexture;
				}
				return NGUITexture;
			}
		}

		private Material NMaterial
		{
			get
			{
				if (NGUIMaterial == null)
				{
					_genNMat = new Material(shader);
					NGUIMaterial = _genNMat;
					NGUIMaterial.mainTexture = NTexture;
					material = NGUIMaterial;
				}
				return NGUIMaterial;
			}
		}

		public Renderer Mesh => GetComponent<Renderer>();

		public Material MainMaterial
		{
			get
			{
				InitMaterial();
				return _meshMaterial;
			}
		}

		public Color MaterialColor
		{
			get
			{
				if ((bool)MainMaterial && MainMaterial.HasProperty(_shaderColor))
				{
					return MainMaterial.GetColor(_shaderColor);
				}
				return Color.white;
			}
			set
			{
				if ((bool)MainMaterial && MainMaterial.HasProperty(_shaderColor))
				{
					base.color = value;
					MainMaterial.SetColor(_shaderColor, value);
				}
			}
		}

		public void OnPrefab()
		{
			if ((bool)_originalMaterial && (bool)Mesh)
			{
				_meshMaterial = _originalMaterial;
				Mesh.sharedMaterial = _originalMaterial;
			}
		}

		protected override void OnEnable()
		{
			Mesh.enabled = true;
			mainTexture = NTexture;
			material = NMaterial;
			base.onRender = OnRender;
			base.OnEnable();
		}

		protected override void OnStart()
		{
			InitMaterial();
			base.OnStart();
		}

		protected override void OnDisable()
		{
			Mesh.enabled = false;
			base.OnDisable();
		}

		private void DestroyMyGen()
		{
			if (_genMeshMat != null)
			{
				Object.DestroyImmediate(_genMeshMat);
			}
			_genMeshMat = null;
		}

		protected override void OnDestroy()
		{
			Mesh.enabled = true;
			DestroyMyGen();
			if ((bool)_originalMaterial && (bool)Mesh)
			{
				Mesh.sharedMaterial = _originalMaterial;
			}
			base.OnDestroy();
		}

		public static void OnQuit()
		{
			if (_genTexture != null)
			{
				Object.DestroyImmediate(_genTexture);
				_genTexture = null;
			}
			if (_genNMat != null)
			{
				Object.DestroyImmediate(_genNMat);
			}
			_genNMat = null;
		}

		private void InitMaterial()
		{
			if (!_originalMaterial && (bool)Mesh && (bool)Mesh.sharedMaterial)
			{
				_originalMaterial = Mesh.sharedMaterial;
				_originalID = _originalMaterial.GetInstanceID();
			}
			if (!_originalMaterial)
			{
				return;
			}
			if (!_meshMaterial || _selfID != GetInstanceID() || _originalID != _originalMaterial.GetInstanceID())
			{
				_selfID = GetInstanceID();
				_originalID = _originalMaterial.GetInstanceID();
				_meshMaterial = null;
				DestroyMyGen();
				_genMeshMat = new Material(_originalMaterial);
				_meshMaterial = _genMeshMat;
				_meshMaterial.name += "(C)";
				Mesh.sharedMaterial = _meshMaterial;
				base.color = MaterialColor;
			}
			if ((bool)_meshMaterial && _meshMaterial != Mesh.sharedMaterial)
			{
				if (Mesh.sharedMaterial != null && Mesh.sharedMaterial != _originalMaterial)
				{
					Object.DestroyImmediate(Mesh.sharedMaterial);
				}
				Mesh.sharedMaterial = _meshMaterial;
			}
		}

		private void OnRender(Material mat)
		{
			if ((bool)MainMaterial)
			{
				MainMaterial.renderQueue = mat.renderQueue;
			}
		}
	}
}
