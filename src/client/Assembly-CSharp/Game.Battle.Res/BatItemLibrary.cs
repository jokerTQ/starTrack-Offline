using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.Res
{
	public class BatItemLibrary : MonoBehaviour
	{
		private Dictionary<string, GameObject> _library;

		public GameObject GetElement(string name)
		{
			GameObject value = null;
			if (!_library.TryGetValue(name, out value))
			{
				return null;
			}
			return value;
		}

		private void Awake()
		{
			Init();
		}

		private void Init()
		{
			if (_library == null)
			{
				_library = new Dictionary<string, GameObject>();
				for (int i = 0; i < base.transform.childCount; i++)
				{
					GameObject gameObject = base.transform.GetChild(i).gameObject;
					_library.Add(gameObject.name, gameObject);
				}
			}
		}
	}
}
