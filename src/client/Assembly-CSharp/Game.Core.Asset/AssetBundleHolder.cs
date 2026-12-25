using System.Collections.Generic;
using Game.Core.Common;
using UnityEngine;

namespace Game.Core.Asset
{
	public class AssetBundleHolder : ScriptableObject, IBundleVerHolder
	{
		[SerializeField]
		[NonEditableField]
		private SerializableDicOfStringString _mappingPathSerializeDic;

		[SerializeField]
		[NonEditableField]
		private SerializableDicOfStringStringList _dependencyFileSerializeDic;

		[SerializeField]
		[NonEditableField]
		private SerializableDicOfStringAssetBundleInfo _assetBundleVersionSerializeDic;

		public SerializableDicOfStringString MappingPathSerializeDic => _mappingPathSerializeDic;

		public SerializableDicOfStringStringList DependencyFileSerializeDic => _dependencyFileSerializeDic;

		public SerializableDicOfStringAssetBundleInfo AssetBundleVersionSerializeDic => _assetBundleVersionSerializeDic;

		public string GetMappingPath(string file)
		{
			return (!_mappingPathSerializeDic.ContainsKey(file)) ? string.Empty : _mappingPathSerializeDic[file];
		}

		public bool HasMappingPath(string file)
		{
			return _mappingPathSerializeDic.ContainsKey(file);
		}

		public int GetDependencyFileCount(string file)
		{
			if (_dependencyFileSerializeDic.ContainsKey(file))
			{
				return _dependencyFileSerializeDic[file].List.Count;
			}
			return 0;
		}

		public List<string> GetDependencyFile(string file)
		{
			return (!_dependencyFileSerializeDic.ContainsKey(file)) ? new List<string>() : new List<string>(_dependencyFileSerializeDic[file].List);
		}

		public bool FindAssetBundleInfo(string abdFile)
		{
			return _assetBundleVersionSerializeDic.ContainsKey(abdFile);
		}

		public AssetBundleInfo GetAssetBundleInfo(string abdFile)
		{
			return (!_assetBundleVersionSerializeDic.ContainsKey(abdFile)) ? default(AssetBundleInfo) : _assetBundleVersionSerializeDic[abdFile];
		}

		public string GetHolderString()
		{
			List<string> list = new List<string>(_mappingPathSerializeDic.Count);
			list.Add(string.Format("{0,-64} --> {1}\t{2}", "Assets", "Bundle", "Version"));
			using (IEnumerator<KeyValuePair<string, string>> enumerator = _mappingPathSerializeDic.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string item = $"{enumerator.Current.Key,-64} --> {enumerator.Current.Value}\t{_assetBundleVersionSerializeDic[enumerator.Current.Value].Version}";
					list.Add(item);
				}
			}
			return string.Join("\n", list.ToArray());
		}

		public int GetBundleVersion(string abdFile)
		{
			return GetAssetBundleInfo(abdFile).Version;
		}

		public List<string> GetAllDownloadObjectAddress()
		{
			int count = AssetBundleVersionSerializeDic.Keys.Count;
			string[] array = new string[count];
			AssetBundleVersionSerializeDic.Keys.CopyTo(array, 0);
			return new List<string>(array);
		}

		private void Awake()
		{
			if (_mappingPathSerializeDic == null)
			{
				_mappingPathSerializeDic = new SerializableDicOfStringString();
			}
			if (_dependencyFileSerializeDic == null)
			{
				_dependencyFileSerializeDic = new SerializableDicOfStringStringList();
			}
			if (_assetBundleVersionSerializeDic == null)
			{
				_assetBundleVersionSerializeDic = new SerializableDicOfStringAssetBundleInfo();
			}
		}
	}
}
