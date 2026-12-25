using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2.Edit
{
	public class RoomModuleGenerator
	{
		private Dictionary<string, Material> _cache;

		public RoomModuleGenerator()
		{
			_cache = new Dictionary<string, Material>();
		}

		public GameObject GetModule(RoomSourceData roomMaterial, RotateDegree degree)
		{
			Material material = GetMaterial(roomMaterial, degree);
			GameObject gameObject = CreateSnapShot(roomMaterial.RoomMaterialName, (int)roomMaterial.RoomData.BuildType);
			gameObject.renderer.material = material;
			return gameObject;
		}

		public Material GetMaterial(RoomSourceData roomMaterial, RotateDegree degree)
		{
			string key = GetKey(roomMaterial.RoomMaterialName, degree);
			if (HasMatarial(key))
			{
				return _cache[key];
			}
			return CreateMaterial(roomMaterial, degree);
		}

		private Material CreateMaterial(RoomSourceData roomMaterial, RotateDegree degree)
		{
			Material material = new Material(Shader.Find("Unlit/Texture"));
			string key = GetKey(roomMaterial.RoomMaterialName, degree);
			_cache.Add(key, material);
			RoomSnapShotCreater.CreateMaterial(material, key, roomMaterial, degree);
			return material;
		}

		private bool HasMatarial(string key)
		{
			return _cache.ContainsKey(key);
		}

		private string GetKey(string roomMaterialName, RotateDegree degree)
		{
			return $"{roomMaterialName}_{degree}";
		}

		private GameObject CreateSnapShot(string name, int size)
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
			gameObject.name = name;
			gameObject.transform.rotation = Quaternion.Euler(new Vector3(90f, 0f, 0f));
			gameObject.transform.localScale = new Vector3(size, size, 0f);
			return gameObject;
		}
	}
}
