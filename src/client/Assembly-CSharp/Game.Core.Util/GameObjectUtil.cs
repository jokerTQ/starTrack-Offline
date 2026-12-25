using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Util
{
	public static class GameObjectUtil
	{
		public static T CreateAndAddComponent<T>() where T : Component
		{
			return CreateAndAddComponent<T>(typeof(T).Name);
		}

		public static T CreateAndAddComponent<T>(string preferredName, string gameObjTag = null) where T : Component
		{
			GameObject gameObject = new GameObject(preferredName);
			if (!string.IsNullOrEmpty(gameObjTag))
			{
				gameObject.tag = gameObjTag;
			}
			return gameObject.AddComponent<T>();
		}

		public static GameObject[] FindRootGameObjects()
		{
			List<GameObject> list = new List<GameObject>();
			Transform[] array = Object.FindObjectsOfType<Transform>();
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].parent == null)
				{
					list.Add(array[i].gameObject);
				}
			}
			return list.ToArray();
		}

		public static List<GameObject> FindRootGameObjects(IList<GameObject> gos)
		{
			List<GameObject> list = new List<GameObject>();
			HashSet<Transform> hashSet = new HashSet<Transform>();
			for (int i = 0; i < gos.Count; i++)
			{
				Transform[] componentsInChildren = gos[i].GetComponentsInChildren<Transform>();
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					hashSet.Add(componentsInChildren[j]);
				}
			}
			for (int k = 0; k < gos.Count; k++)
			{
				if (gos[k].transform.parent == null)
				{
					list.Add(gos[k]);
				}
				else if (!hashSet.Contains(gos[k].transform.parent))
				{
					list.Add(gos[k]);
				}
			}
			return list;
		}
	}
}
