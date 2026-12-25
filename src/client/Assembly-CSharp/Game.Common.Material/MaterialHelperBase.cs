using System;
using TitanUtil;
using UnityEngine;

namespace Game.Common.Material
{
	public abstract class MaterialHelperBase : IDisposable
	{
		private UnityEngine.Material _mat;

		public UnityEngine.Material Material
		{
			get
			{
				return _mat;
			}
			set
			{
				if (value.shader == null || value.shader.name != ExpectedShaderName)
				{
					Log.Warn("Expected shader '{0}' not found", ExpectedShaderName);
				}
				_mat = value;
			}
		}

		public abstract string ExpectedShaderName { get; }

		public MaterialHelperBase(UnityEngine.Material mat = null)
		{
			if (mat != null)
			{
				Material = mat;
			}
		}

		public void Dispose()
		{
			if (_mat != null)
			{
				UnityEngine.Object.DestroyImmediate(_mat);
				_mat = null;
			}
		}
	}
}
