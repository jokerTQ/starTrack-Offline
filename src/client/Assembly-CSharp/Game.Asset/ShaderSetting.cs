using System.Collections.Generic;
using UnityEngine;

namespace Game.Asset
{
	public class ShaderSetting : MonoBehaviour
	{
		[SerializeField]
		private List<Shader> _shaderTabel = new List<Shader>();

		public int Count => _shaderTabel.Count;

		public bool Has(Shader shader)
		{
			return _shaderTabel.Contains(shader);
		}

		public void Add(Shader shader)
		{
			if (!_shaderTabel.Contains(shader))
			{
				_shaderTabel.Add(shader);
			}
		}

		public void Remove(Shader shader)
		{
			if (_shaderTabel.Contains(shader))
			{
				_shaderTabel.Remove(shader);
			}
		}

		public void Clear()
		{
			_shaderTabel.Clear();
		}

		public void Sort()
		{
			_shaderTabel.RemoveAll(RemoveNull);
			_shaderTabel.Sort(Compare);
		}

		private static bool RemoveNull(Shader s)
		{
			return s == null;
		}

		private static int Compare(Shader s1, Shader s2)
		{
			return s1.name.CompareTo(s2.name);
		}
	}
}
