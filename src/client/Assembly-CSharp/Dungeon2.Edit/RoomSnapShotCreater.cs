using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2.Edit
{
	public class RoomSnapShotCreater
	{
		private class Commanad
		{
			public Material Mat { get; private set; }

			public string Key { get; private set; }

			public RoomSourceData RoomMaterial { get; private set; }

			public RotateDegree Degree { get; private set; }

			public Commanad(Material mat, string key, RoomSourceData roomMaterial, RotateDegree degree)
			{
				Mat = mat;
				Key = key;
				RoomMaterial = roomMaterial;
				Degree = degree;
			}
		}

		private static readonly Vector3 SNAPSHOT_CAM_POS = new Vector3(200f, 80f, 0f);

		private static Queue<Commanad> _cmdQueues = new Queue<Commanad>();

		private static int _loadedAmount = 0;

		private static int _loadedTotal = 0;

		private Camera _shotCam;

		private Material _mat;

		private GameObject _root;

		public static bool IsWorking { get; private set; }

		public static string LoadingSourceName { get; private set; }

		public static float Progress
		{
			get
			{
				if (_cmdQueues.Count <= 0)
				{
					return 0f;
				}
				return (float)_loadedAmount / (float)_loadedTotal;
			}
		}

		public static void CreateMaterial(Material mat, string key, RoomSourceData roomMaterial, RotateDegree degree)
		{
			Commanad item = new Commanad(mat, key, roomMaterial, degree);
			_cmdQueues.Enqueue(item);
			_loadedTotal++;
			if (!IsWorking)
			{
				CheckNext();
			}
		}

		private static void CheckNext()
		{
			if (_cmdQueues.Count > 0)
			{
				Commanad cmd = _cmdQueues.Dequeue();
				ExecuteCommand(cmd);
				return;
			}
			IsWorking = false;
			LoadingSourceName = string.Empty;
			_loadedAmount = 0;
			_loadedTotal = 0;
		}

		private static void ExecuteCommand(Commanad cmd)
		{
			LoadingSourceName = cmd.Key;
			IsWorking = true;
			RoomSnapShotCreater roomSnapShotCreater = new RoomSnapShotCreater();
			roomSnapShotCreater.BuildMaterial(cmd.Mat, cmd.Key, cmd.RoomMaterial, cmd.Degree);
		}

		private void BuildMaterial(Material mat, string key, RoomSourceData roomMaterial, RotateDegree degree)
		{
			_mat = mat;
			CreateModule(key, roomMaterial, degree);
		}

		private void CreateModule(string key, RoomSourceData roomMaterial, RotateDegree degree)
		{
			string modelName = roomMaterial.RoomData.ModelName;
			string path = string.Join("/", new string[2]
			{
				DungeonDefine.ROOT_ART_ROOM_PREFAB_PATH,
				modelName + ".prefab"
			});
			GameObject gameObject = DungeonUtil.LoadRoomPrefab(path);
			DungeonArtEnvSetting component = gameObject.GetComponent<DungeonArtEnvSetting>();
			if (component == null)
			{
				Debug.LogError("DungeonArtEnvSetting component do not exist in the prefab: " + modelName);
				return;
			}
			if (_root == null)
			{
				GameObject gameObject2 = GameObject.Find("ModelRoot");
				if (gameObject2 != null)
				{
					_root = gameObject2;
				}
				else
				{
					_root = new GameObject("ModelRoot");
				}
			}
			if (_root.transform.childCount != 0)
			{
				int childCount = _root.transform.childCount;
				for (int i = 0; i < childCount; i++)
				{
					Object.Destroy(_root.transform.GetChild(i).gameObject);
				}
			}
			gameObject.transform.localRotation = Quaternion.Euler(new Vector3(0f, (float)degree, 0f));
			gameObject.transform.parent = _root.transform;
			_root.transform.localPosition = new Vector3(200f, 0f, 0f);
			gameObject.transform.localPosition = Vector3.zero;
			OnLoadModuleComplete(gameObject, component.MapSize);
		}

		private Camera GetShotCamera()
		{
			if (_shotCam == null)
			{
				_shotCam = GameObject.Find("ScreenShotCamera").camera;
			}
			return _shotCam;
		}

		private void OnLoadModuleComplete(GameObject go, params object[] args)
		{
			_loadedAmount++;
			int num = (int)args[0];
			Camera camera = GameObject.Find("ScreenShotCamera").camera;
			camera.orthographicSize = num / 2;
			ResetScreenCameraPos(camera, num);
			RenderTex(_mat, camera);
			Object.DestroyImmediate(go);
			CheckNext();
		}

		private void ResetScreenCameraPos(Camera camera, int size)
		{
			camera.transform.position = SNAPSHOT_CAM_POS;
			camera.orthographicSize = size / 2;
		}

		private void RenderTex(Material mat, Camera cam)
		{
			cam.clearFlags = CameraClearFlags.Color;
			RenderTexture temporary = RenderTexture.GetTemporary(300, 300, 16, RenderTextureFormat.ARGB32);
			temporary.useMipMap = false;
			cam.targetTexture = temporary;
			cam.Render();
			RenderTexture.active = temporary;
			Texture2D texture2D = new Texture2D(300, 300, TextureFormat.RGB24, mipmap: false);
			texture2D.ReadPixels(new Rect(0f, 0f, 300f, 300f), 0, 0);
			texture2D.Apply();
			mat.SetTexture("_MainTex", texture2D);
			RenderTexture.active = null;
			cam.targetTexture = null;
		}
	}
}
