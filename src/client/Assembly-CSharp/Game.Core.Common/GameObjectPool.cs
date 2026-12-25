using System.Collections.Generic;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Core.Common
{
	public class GameObjectPool
	{
		private int _capacity;

		private List<GameObject> _pool;

		private GameObject _original;

		public int Capacity
		{
			get
			{
				return _capacity;
			}
			set
			{
				_capacity = Mathf.Clamp(value, 0, int.MaxValue);
				if (_capacity > _pool.Count)
				{
					int num = _pool.Count - _capacity;
					for (int i = 0; i < num; i++)
					{
						Object.Destroy(GetRoCloneGameObject);
					}
				}
			}
		}

		private bool IsFull => _pool.Count >= Capacity;

		private Transform PoolParent { get; set; }

		private GameObject GetRoCloneGameObject
		{
			get
			{
				GameObject gameObject = null;
				if (_pool.Count != 0)
				{
					gameObject = _pool[0];
					_pool.RemoveAt(0);
				}
				if (!gameObject)
				{
					gameObject = GetClone();
				}
				return gameObject;
			}
		}

		private GameObject Storage { get; set; }

		private GameObject Original
		{
			get
			{
				return _original;
			}
			set
			{
				_original = value;
				_original.transform.parent = Storage.transform;
			}
		}

		private bool IsDestroy
		{
			get
			{
				return !Storage;
			}
			set
			{
				if (value)
				{
					PoolParent = null;
					Object.Destroy(Original);
					Object.Destroy(Storage);
					_pool = null;
				}
			}
		}

		public GameObjectPool(Transform parent, Component original)
		{
			Constructor(parent, original.gameObject, 10);
		}

		public GameObjectPool(Transform parent, GameObject original)
		{
			Constructor(parent, original, 10);
		}

		public GameObjectPool(Transform parent, Component original, int capacity)
		{
			Constructor(parent, original.gameObject, capacity);
		}

		public GameObjectPool(Transform parent, GameObject original, int capacity)
		{
			Constructor(parent, original, capacity);
		}

		private void Constructor(Transform parent, GameObject original, int capacity)
		{
			PoolParent = parent;
			Storage = new GameObject("Pool");
			Storage.SetGoActive(bActive: false);
			Storage.transform.parent = PoolParent;
			Storage.transform.localScale = Vector3.one;
			Original = original;
			_pool = new List<GameObject>();
			Capacity = capacity;
			Prepared();
		}

		public T Get<T>(Transform parent) where T : Component
		{
			if (IsDestroy)
			{
				return (T)null;
			}
			GameObject getRoCloneGameObject = GetRoCloneGameObject;
			if (!getRoCloneGameObject)
			{
				return (T)null;
			}
			T component = getRoCloneGameObject.GetComponent<T>();
			component.transform.parent = parent;
			return component;
		}

		public void Recycle(GameObject gameObject)
		{
			if ((bool)gameObject)
			{
				PooledGameObject component = gameObject.GetComponent<PooledGameObject>();
				if ((bool)component)
				{
					Recycle(component);
				}
			}
		}

		public void Recycle(PooledGameObject obj)
		{
			if ((bool)obj && obj.ID == GetHashCode())
			{
				if (IsDestroy || IsFull)
				{
					Object.Destroy(obj.gameObject);
				}
				else if (!_pool.Contains(obj.gameObject))
				{
					obj.transform.parent = Storage.transform;
					_pool.Add(obj.gameObject);
				}
			}
		}

		public void Destroy()
		{
			if (!IsDestroy)
			{
				IsDestroy = true;
			}
		}

		public void Clear()
		{
			for (int i = 0; i < _pool.Count; i++)
			{
				Object.Destroy(GetRoCloneGameObject);
			}
		}

		private void Prepared()
		{
			if ((bool)Original)
			{
				for (int i = 0; i < 1; i++)
				{
					_pool.Add(GetClone());
				}
			}
		}

		private GameObject GetClone()
		{
			if (!Original)
			{
				return null;
			}
			GameObject gameObject = Storage.transform.CloneAndAddChild(Original.transform, resetLocal: true).gameObject;
			PooledGameObject orAddComponent = gameObject.GetOrAddComponent<PooledGameObject>();
			orAddComponent.Initialize(this);
			return gameObject;
		}
	}
}
