using System.Collections.Generic;
using TitanUtil;
using UnityEngine;

namespace Game.Res.Common
{
	public abstract class MaterialConfBase : BaseGameConf
	{
		[SerializeField]
		private Material[] _materials = new Material[0];

		private Dictionary<string, Material> _materialLookup;

		public Material[] Materials
		{
			get
			{
				return _materials;
			}
			set
			{
				_materials = value;
			}
		}

		public bool HasMaterial(string materialName)
		{
			return _materialLookup.ContainsKey(materialName);
		}

		public Material GetMaterial(string materialName)
		{
			return _materialLookup[materialName];
		}

		private void Awake()
		{
			_materialLookup = new Dictionary<string, Material>();
			for (int i = 0; i < _materials.Length; i++)
			{
				Material material = _materials[i];
				if (!(material == null))
				{
					if (_materialLookup.ContainsKey(material.name))
					{
						Log.Warn("Duplicate material '{0}' detected", material.name);
					}
					_materialLookup[material.name] = material;
				}
			}
		}

		protected override void OnDestroy()
		{
			_materialLookup.Clear();
			_materialLookup = null;
			base.OnDestroy();
		}

		public override void CloneProperties(BaseGameConf setting)
		{
		}
	}
}
