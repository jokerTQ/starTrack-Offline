using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Res.Common
{
	public abstract class MaterialCtrlBase : MonoBehaviour
	{
		private MaterialConfBase _conf;

		private Material _genMat;

		public MaterialConfBase Conf => _conf;

		public bool HasMaterialToAlter(string materialName)
		{
			return _conf.HasMaterial(materialName);
		}

		public string GetMainMaterialName()
		{
			return (!(base.renderer != null)) ? null : base.renderer.sharedMaterial.name;
		}

		public void AlterMainMaterial(string materialName)
		{
			Material material = _conf.GetMaterial(materialName);
			if (base.renderer != null && base.renderer.material != null)
			{
				UnityEngine.Object.Destroy(base.renderer.material);
				_genMat = new Material(material);
				base.renderer.material = _genMat;
			}
		}

		protected abstract Type GetRequiredConfType();

		private void Awake()
		{
			_conf = (MaterialConfBase)base.gameObject.GetOrAddComponent(GetRequiredConfType());
		}

		private void OnDestroy()
		{
			if ((bool)_genMat)
			{
				UnityEngine.Object.DestroyImmediate(_genMat);
			}
		}
	}
}
