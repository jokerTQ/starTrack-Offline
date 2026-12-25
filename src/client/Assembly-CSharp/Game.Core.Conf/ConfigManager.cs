using System;
using System.Collections.Generic;
using Game.Core.Asset;
using Game.Core.Common;
using Game.Core.Res;
using UnityEngine;

namespace Game.Core.Conf
{
	public sealed class ConfigManager : SingletonBase<ConfigManager>
	{
		private sealed class ConfigResSpec : SimpleResSpecBase
		{
			public override string SpecName => base.ResUri.ToString();

			public override int Type => 0;

			public void SetConfigToLoad(string folder, string name)
			{
				base.ResUri = ResUtil.ToAssetUri("conf", folder, name, AssetType.SCRIPTABLE_OBJECT, string.Empty);
			}
		}

		private Dictionary<Type, ScriptableObject> _configs;

		private Dictionary<string, Type> _configAis;

		public int NumConfigs => _configs.Count;

		public ConfigException Error { get; private set; }

		public bool HasConfig<T>() where T : ScriptableObject
		{
			return HasConfig(typeof(T));
		}

		public bool HasConfig(string name)
		{
			Type value = null;
			if (!_configAis.TryGetValue(name, out value))
			{
				return false;
			}
			return HasConfig(value);
		}

		public bool HasConfig(Type type)
		{
			return _configs.ContainsKey(type);
		}

		public T GetConfig<T>() where T : ScriptableObject
		{
			return (T)GetConfig(typeof(T));
		}

		public ScriptableObject GetConfig(string name)
		{
			Type value = null;
			if (!_configAis.TryGetValue(name, out value))
			{
				throw new ConfigException(1, name);
			}
			return GetConfig(value);
		}

		public ScriptableObject GetConfig(Type type)
		{
			if (!HasConfig(type))
			{
				throw new ConfigException(1, type.ToString());
			}
			return _configs[type];
		}

		public void LoadAllConfigs(ScriptableObject[] aryConfigs)
		{
			if (aryConfigs == null || aryConfigs.Length <= 0)
			{
				Error = new ConfigException(3);
				return;
			}
			Debug.Log("ConfigManager:LoadAllConfigs");
			Error = null;
			Dictionary<Type, ScriptableObject> configs = _configs;
			_configs = new Dictionary<Type, ScriptableObject>();
			for (int i = 0; i < aryConfigs.Length; i++)
			{
				Type type = aryConfigs[i].GetType();
				_configs[type] = aryConfigs[i];
			}
			using (Dictionary<string, Type>.Enumerator enumerator = _configAis.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!_configs.ContainsKey(enumerator.Current.Value))
					{
						Error = new ConfigException(1, enumerator.Current.Key);
						break;
					}
				}
			}
			if (Error != null)
			{
				_configs = configs;
			}
		}

		private void Awake()
		{
			_configs = new Dictionary<Type, ScriptableObject>();
			_configAis = ScanUtil_AutoGen.S_ConfigAttrs;
			Error = null;
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				_configs.Clear();
				_configs = null;
			}
		}
	}
}
