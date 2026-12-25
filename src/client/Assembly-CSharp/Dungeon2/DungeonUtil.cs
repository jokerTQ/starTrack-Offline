using System;
using System.IO;
using Game.Common;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Design;
using Newtonsoft.Json;
using UnityEngine;

namespace Dungeon2
{
	public class DungeonUtil
	{
		public static void SetInteractMovable(IDungeonInteract interact, bool movable)
		{
			DebugTool.Log(10, "設定互動物件: {0} 移動狀態: {1}", interact.GetName(), movable);
			Vector3 position = interact.GetPosition();
			SingletonBase<DungeonManager>.Instance.SetMovable(position, movable);
		}

		public static int GetFloorX(Vector3 pos)
		{
			return Mathf.FloorToInt(pos.x);
		}

		public static int GetFloorY(Vector3 pos)
		{
			return Mathf.FloorToInt(pos.z);
		}

		public static bool InInteractRange(Vector3 selfPos, Vector3 selfForward, Vector3 targetPos, float radius, float angle)
		{
			selfPos.x = Mathf.Ceil(selfPos.x);
			selfPos.y = Mathf.Ceil(selfPos.y);
			selfPos.z = Mathf.Ceil(selfPos.z);
			targetPos.x = Mathf.Ceil(targetPos.x);
			targetPos.y = Mathf.Ceil(targetPos.y);
			targetPos.z = Mathf.Ceil(targetPos.z);
			float num = Vector3.Distance(selfPos, targetPos);
			Vector3 from = targetPos - selfPos;
			float num2 = Vector3.Angle(from, selfForward);
			bool flag = num <= radius;
			bool flag2 = num2 <= angle * 0.5f;
			return flag && flag2;
		}

		public static Vector3 GetSmoothMoveTarget(Vector3 start, Vector3 end, float speed = 5f)
		{
			if (start == end)
			{
				return end;
			}
			if (speed <= 0f)
			{
				return start;
			}
			Vector3 vector = start + (end - start).normalized * Time.deltaTime * speed;
			float num = (float)Math.Round(Vector3.Distance(end, start), 2);
			float num2 = (float)Math.Round(Vector3.Distance(start, vector), 2);
			if (num2 == 0f || num <= num2)
			{
				return end;
			}
			return vector;
		}

		public static GameObject LoadRoomPrefab(string path)
		{
			GameObject original = Resources.LoadAssetAtPath<GameObject>(path);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(original, Vector3.zero, Quaternion.Euler(Vector3.zero));
			gameObject.name = fileNameWithoutExtension;
			return gameObject;
		}

		public static string GetFolderNamePath(string targetPath, string tileName, bool usingRoot)
		{
			string text = $"{targetPath}/{tileName}";
			if (usingRoot)
			{
				text = $"{DungeonDefine.ROOT_PATH}/{text}";
			}
			return text;
		}

		public static string CombineFilePath(string path, string moduleName, string extension)
		{
			return $"{path}/{moduleName}.{extension}";
		}

		public static GameObject LoadProp(string modelName)
		{
			string folderNamePath = GetFolderNamePath(DungeonDefine.ART_DECO_PATH, modelName, usingRoot: true);
			return LoadGameObjectByResource(folderNamePath, modelName);
		}

		public static GameObject LoadToken(string modelName)
		{
			string folderNamePath = GetFolderNamePath(DungeonDefine.ART_TOKEN_PATH, modelName, usingRoot: true);
			return LoadGameObjectByResource(folderNamePath, modelName);
		}

		public static GameObject LoadChar(string modelName)
		{
			string folderNamePath = GetFolderNamePath(DungeonDefine.ART_CHARACTER_PATH, modelName, usingRoot: true);
			return LoadGameObjectByResource(folderNamePath, modelName);
		}

		private static GameObject LoadGameObjectByResource(string folderPath, string modelName)
		{
			folderPath = CombineFilePath(folderPath, modelName, "prefab");
			return Resources.LoadAssetAtPath<GameObject>(folderPath);
		}

		public static void ClearModule(string ModuleName = "Module")
		{
			GameObject gameObject = GameObject.Find(ModuleName);
			if (gameObject != null)
			{
				UnityEngine.Object.DestroyImmediate(gameObject);
			}
		}

		public static Point GetEntrancePosition(int size, Direction dir, EntranceType type)
		{
			Point point = null;
			switch (GetBuildingEntrance(dir, type))
			{
			case BuildingEntrance.N0:
				return new Point(size / 2 - 1, size - 1);
			case BuildingEntrance.N1:
				return new Point(size / 2, size - 1);
			case BuildingEntrance.E0:
				return new Point(size - 1, size / 2);
			case BuildingEntrance.E1:
				return new Point(size - 1, size / 2 - 1);
			case BuildingEntrance.S0:
				return new Point(size / 2, 0);
			case BuildingEntrance.S1:
				return new Point(size / 2 - 1, 0);
			case BuildingEntrance.W0:
				return new Point(0, size / 2 - 1);
			case BuildingEntrance.W1:
				return new Point(0, size / 2);
			default:
				return Point.none;
			}
		}

		public static BuildingEntrance GetBuildingEntrance(Direction dir, EntranceType type)
		{
			BuildingEntrance result = BuildingEntrance.UNKNOW;
			switch (type)
			{
			case EntranceType.Entrance0:
				switch (dir)
				{
				case Direction.Up:
					result = BuildingEntrance.N0;
					break;
				case Direction.Right:
					result = BuildingEntrance.E0;
					break;
				case Direction.Down:
					result = BuildingEntrance.S0;
					break;
				case Direction.Left:
					result = BuildingEntrance.W0;
					break;
				}
				break;
			case EntranceType.Entrance1:
				switch (dir)
				{
				case Direction.Up:
					result = BuildingEntrance.N1;
					break;
				case Direction.Right:
					result = BuildingEntrance.E1;
					break;
				case Direction.Down:
					result = BuildingEntrance.S1;
					break;
				case Direction.Left:
					result = BuildingEntrance.W1;
					break;
				}
				break;
			}
			return result;
		}

		public static string DungeonDataSerialize(object obj)
		{
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
			jsonSerializerSettings.ContractResolver = new DictionaryEnumKeyContractResolver();
			jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
			return JsonConvert.SerializeObject(obj, Formatting.None, jsonSerializerSettings);
		}

		public static T DeserializeObject<T>(string jsonString, params JsonConverter[] converters)
		{
			T obj = default(T);
			JsonSerializationUtil.DeserializeObject(jsonString, ref obj, converters);
			return obj;
		}

		public static string GetInstanceName(int instanceId)
		{
			R_DesignDgnInstanceForm dungeonInstanceForm = RTDesignUtil.DungeonInstanceForm;
			return dungeonInstanceForm.GetRow(instanceId).InstName;
		}

		public static string GetSectionName(int section_id)
		{
			R_DesignDgnSectionForm dungeonSectionForm = RTDesignUtil.DungeonSectionForm;
			return dungeonSectionForm.GetRow(section_id).SecName;
		}
	}
}
