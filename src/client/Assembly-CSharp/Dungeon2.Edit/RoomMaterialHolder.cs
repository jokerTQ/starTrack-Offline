using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Res;
using Game.Res.Json;
using TitanUtil;
using UnityEngine;

namespace Dungeon2.Edit
{
	public class RoomMaterialHolder
	{
		private Dictionary<string, RoomMaterial> _settings;

		public RoomMaterialHolder()
		{
			_settings = new Dictionary<string, RoomMaterial>();
		}

		public void LoadDesignData(string path, string dataName, Action<string> cb)
		{
			JsonResSpec jsonResSpec = new JsonResSpec();
			jsonResSpec.SetPrefabToLoad(path, dataName);
			SingletonBase<ResManager>.Instance.Acquire<TextAsset>(jsonResSpec, DesignDataLoadComplete, new object[3] { dataName, path, cb });
		}

		private void DesignDataLoadComplete(TextAsset resObj, ExceptionBase resException, params object[] args)
		{
			if (resException != null)
			{
				Log.Exception(resException, "Load Dungeon Desgin Data Json File Error line.29");
				return;
			}
			string text = (string)args[0];
			string path = (string)args[1];
			Action<string> action = (Action<string>)args[2];
			_settings.Add(text, new RoomMaterial(text, path));
			action?.Invoke(text);
		}

		public bool HasData(string designName)
		{
			return _settings.ContainsKey(designName);
		}

		public RoomMaterial GetData(string designName)
		{
			if (!HasData(designName))
			{
				return null;
			}
			return _settings[designName];
		}
	}
}
