using UnityEngine;

namespace Game.Battle.Common
{
	public abstract class ManagerBase
	{
		public GameObject gameObject { get; set; }

		public ManagerBase(string name, Transform parent)
		{
			gameObject = new GameObject(name);
			gameObject.transform.parent = parent;
		}

		protected T AddComponent<T>() where T : MonoBehaviour
		{
			return gameObject.AddComponent<T>();
		}

		protected T WillGetComponent<T>() where T : MonoBehaviour
		{
			T val = gameObject.GetComponent<T>();
			if (val == null)
			{
				val = gameObject.AddComponent<T>();
			}
			return val;
		}
	}
}
