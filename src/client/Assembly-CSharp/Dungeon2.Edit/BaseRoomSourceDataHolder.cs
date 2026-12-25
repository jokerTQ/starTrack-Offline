using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Res;
using UnityEngine;

namespace Dungeon2.Edit
{
	public class BaseRoomSourceDataHolder<T> where T : class
	{
		private Dictionary<string, T> _settings;

		private IDataConverter _converter;

		public BaseRoomSourceDataHolder(IDataConverter converter)
		{
			_settings = new Dictionary<string, T>();
			_converter = converter;
		}

		public void LoadRoomData(string path, string dataName, Action<string> cb)
		{
			TextResSpec textResSpec = new TextResSpec();
			textResSpec.SetPrefabToLoad(path, dataName);
			SingletonBase<ResManager>.Instance.Acquire<TextAsset>(textResSpec, DataLoadComplete, new object[3] { dataName, path, cb });
		}

		private void DataLoadComplete(TextAsset resObj, ExceptionBase resException, params object[] args)
		{
			if (resException != null)
			{
				Debug.LogException(resException);
				return;
			}
			string text = (string)args[0];
			string text2 = (string)args[1];
			Action<string> action = (Action<string>)args[2];
			if (!HasData(text))
			{
				IDataConverter converter = _converter;
				converter.Reset();
				converter.StartParse(resObj.text);
				T value = (T)Activator.CreateInstance(typeof(T), text, text2, converter.Get());
				_settings.Add(text, value);
			}
			action?.Invoke(text);
		}

		public bool HasData(string designName)
		{
			return _settings.ContainsKey(designName);
		}

		public T GetData(string designName)
		{
			if (!HasData(designName))
			{
				return (T)null;
			}
			return _settings[designName];
		}
	}
}
