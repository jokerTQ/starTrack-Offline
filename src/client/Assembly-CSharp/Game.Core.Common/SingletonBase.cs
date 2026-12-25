using Game.Core.Util;
using TitanUtil;
using UnityEngine;

namespace Game.Core.Common
{
	public abstract class SingletonBase<T> : MonoBehaviour where T : MonoBehaviour
	{
		private const string _SINGLETON_TAG = "Singleton";

		private static T _instance;

		public static T Instance
		{
			get
			{
				if (_instance == null)
				{
					string text = typeof(T).Name;
					GameObject[] array = GameObject.FindGameObjectsWithTag("Singleton");
					for (int i = 0; i < array.Length; i++)
					{
						_instance = array[i].GetComponent<T>();
						if (_instance != null)
						{
							break;
						}
					}
					if (_instance == null)
					{
						if (GameRuntime.IsShuttingDown)
						{
							Log.Warn("You should not access '{0}' when game shutting down", text);
							return (T)null;
						}
						if (BR.GDeveLog)
						{
							Debug.Log("<color=green>建立了 SingletonBase " + text + "</color>");
						}
						_instance = GameObjectUtil.CreateAndAddComponent<T>(text, "Singleton");
					}
					SingletonTracker component = _instance.GetComponent<SingletonTracker>();
					if (component == null)
					{
						_instance.gameObject.AddComponent<SingletonTracker>();
					}
					Object.DontDestroyOnLoad(_instance.gameObject);
				}
				return _instance;
			}
		}

		public static T FInstanced => _instance;

		public static void Touch()
		{
			T instance = Instance;
		}
	}
}
