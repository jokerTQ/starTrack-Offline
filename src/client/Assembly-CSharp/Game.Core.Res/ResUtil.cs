using System;
using System.IO;
using Game.Core.Asset;
using UnityEngine;

namespace Game.Core.Res
{
	public sealed class ResUtil
	{
		public static void Destroy(UnityEngine.Object obj)
		{
			if (obj is Component)
			{
				UnityEngine.Object.Destroy(((Component)obj).gameObject);
			}
			else
			{
				UnityEngine.Object.Destroy(obj);
			}
		}

		public static void TrySetActive(UnityEngine.Object obj, bool active)
		{
			GameObject gameObject = TryGetGameObject(obj);
			if ((bool)gameObject)
			{
				gameObject.SetGoActive(active);
			}
		}

		public static void TrySetParent(UnityEngine.Object obj, Transform parent)
		{
			GameObject gameObject = TryGetGameObject(obj);
			if (gameObject != null)
			{
				gameObject.transform.parent = parent;
			}
		}

		public static GameObject TryGetGameObject(UnityEngine.Object obj)
		{
			GameObject result = null;
			if (obj != null)
			{
				if (obj is GameObject)
				{
					result = (GameObject)obj;
				}
				else if (obj is Component)
				{
					result = ((Component)obj).gameObject;
				}
			}
			return result;
		}

		public static AssetUri ToAssetUri(string path, Type type, string ext = "")
		{
			string directoryName = Path.GetDirectoryName(path);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
			return new AssetUri(directoryName, fileNameWithoutExtension, type, ext);
		}

		public static AssetUri ToAssetUri(string root, string name, Type type, string ext = "")
		{
			return ToAssetUri(root, null, name, type, ext);
		}

		public static AssetUri ToAssetUri(string root, string folder, string name, Type type, string ext = "")
		{
			string text = root;
			if (!string.IsNullOrEmpty(folder))
			{
				text = $"{text}/{folder}";
			}
			return new AssetUri(text, name, type, ext);
		}
	}
}
