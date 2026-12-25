using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2.Edit
{
	public class TokenGenarator
	{
		private Dictionary<string, GameObject> _childs = new Dictionary<string, GameObject>();

		private GameObject _tokentModule;

		public GameObject TokentModule
		{
			get
			{
				if (_tokentModule == null)
				{
					_tokentModule = new GameObject("Tokens");
				}
				return _tokentModule;
			}
		}

		public void Create(NodeData setting)
		{
			UpdateInteract(setting);
		}

		private void UpdateInteract(NodeData setting)
		{
			if (setting.HasInteract())
			{
				CreateGameObject(setting);
				return;
			}
			string keyName = setting.KeyName;
			if (_childs.ContainsKey(keyName))
			{
				UnityEngine.Object.Destroy(_childs[keyName]);
				_childs.Remove(keyName);
			}
		}

		private void CreateGameObject(NodeData setting)
		{
			if (CheckChildTheSame(setting))
			{
				GameObject tokenTile = GetTokenTile(setting);
				Transform child = tokenTile.transform.GetChild(0);
				if (child != null)
				{
					child.rotation = DirectionToQuaternion(setting.Interact.Dir);
				}
				return;
			}
			GameObject tokenTile2 = GetTokenTile(setting);
			if (tokenTile2.transform.childCount > 0)
			{
				for (int i = 0; i < tokenTile2.transform.childCount; i++)
				{
					Transform child2 = tokenTile2.transform.GetChild(i);
					UnityEngine.Object.Destroy(child2.gameObject);
				}
			}
			GameObject gameObject;
			if (setting.Interact.ModelName == "empty")
			{
				gameObject = new GameObject();
				gameObject.name = setting.Interact.ModelName;
				gameObject.transform.SetParent(tokenTile2.transform, worldPositionStays: true);
				return;
			}
			gameObject = CreateGameObjectAsset(setting.Interact.ModelName);
			if (gameObject != null)
			{
				Vector3 coordinate = setting.GetCoordinate();
				GameObject gameObject2 = (GameObject)UnityEngine.Object.Instantiate(gameObject, coordinate, DirectionToQuaternion(setting.Interact.Dir));
				gameObject2.name = setting.Interact.ModelName;
				gameObject2.transform.SetParent(tokenTile2.transform, worldPositionStays: true);
			}
		}

		private bool CheckChildTheSame(NodeData setting)
		{
			GameObject tokenTile = GetTokenTile(setting);
			if (tokenTile.transform.childCount <= 0)
			{
				return false;
			}
			Transform child = tokenTile.transform.GetChild(0);
			if (child.gameObject != null && child.gameObject.name == setting.Interact.ModelName)
			{
				return true;
			}
			return false;
		}

		private GameObject GetTokenTile(NodeData setting)
		{
			string keyName = setting.KeyName;
			if (!_childs.ContainsKey(keyName))
			{
				GameObject gameObject = new GameObject(keyName);
				gameObject.transform.position = setting.GetCoordinate();
				gameObject.transform.parent = TokentModule.transform;
				_childs.Add(keyName, gameObject);
			}
			return _childs[keyName];
		}

		private Quaternion DirectionToQuaternion(InteractDirection direction)
		{
			return Quaternion.Euler(new Vector3(0f, (float)direction, 0f));
		}

		private GameObject CreateGameObjectAsset(string modelName)
		{
			GameObject gameObject = DungeonUtil.LoadToken(modelName);
			if (gameObject == null)
			{
				gameObject = new GameObject();
			}
			gameObject.SetActive(value: true);
			return gameObject;
		}

		public void Destroy()
		{
			_childs.Clear();
			UnityEngine.Object.Destroy(_tokentModule);
			_tokentModule = null;
			GC.Collect();
		}
	}
}
