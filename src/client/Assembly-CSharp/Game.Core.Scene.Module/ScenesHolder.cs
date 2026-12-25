using System;
using System.Collections.Generic;
using Game.Core.Extension;
using TitanUtil;
using UnityEngine;

namespace Game.Core.Scene.Module
{
	public class ScenesHolder : MonoBehaviour
	{
		private List<SceneBase> _subScenes;

		private Dictionary<string, int> _sceneIndexs;

		private Dictionary<Type, int> _sceneTypes;

		public T GetSubScene<T>() where T : SceneBase
		{
			int value = 0;
			if (!_sceneTypes.TryGetValue(typeof(T), out value))
			{
				return (T)null;
			}
			return GetSubScene(value) as T;
		}

		public SceneBase GetSubScene(string sceneName)
		{
			int value = 0;
			if (!_sceneIndexs.TryGetValue(sceneName, out value))
			{
				return null;
			}
			return GetSubScene(value);
		}

		public SceneBase GetSubScene(int idx)
		{
			if (_subScenes.Count > idx)
			{
				return _subScenes[idx];
			}
			return null;
		}

		public int GetScenesAmount()
		{
			return _subScenes.Count;
		}

		public void Map(Action<SceneBase> act)
		{
			if (act != null)
			{
				_subScenes.Map(act);
			}
		}

		public void Clear()
		{
			if (_sceneIndexs != null)
			{
				_sceneIndexs.Clear();
			}
			if (_sceneTypes != null)
			{
				_sceneTypes.Clear();
			}
			if (_subScenes != null && _subScenes.Count > 0)
			{
				for (int i = 0; i < _subScenes.Count; i++)
				{
					BR.KillObject(_subScenes[i]);
				}
				_subScenes.Clear();
			}
			_subScenes = null;
		}

		private void Awake()
		{
			_subScenes = new List<SceneBase>();
			_sceneIndexs = new Dictionary<string, int>();
			_sceneTypes = new Dictionary<Type, int>();
			SceneBase[] componentsInChildren = base.gameObject.GetComponentsInChildren<SceneBase>(includeInactive: true);
			int num = 0;
			foreach (SceneBase sceneBase in componentsInChildren)
			{
				if (sceneBase.name != base.name)
				{
					TryToAccessScene(num, sceneBase);
					num++;
				}
			}
		}

		private void TryToAccessScene(int idx, SceneBase scene)
		{
			try
			{
				_subScenes.Add(scene);
				_sceneIndexs.Add(scene.SceneName, idx);
				_sceneTypes.Add(scene.GetType(), idx);
			}
			catch (Exception ex)
			{
				Log.Exception(ex, "TryToAccessScene exception, access scene name: {0}", scene.SceneName);
			}
		}
	}
}
