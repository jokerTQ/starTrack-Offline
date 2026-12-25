using System;
using Game.Core.Common.Serialization;

namespace Game.Core.Asset
{
	[Serializable]
	public class SerializableDicOfStringAssetBundleInfo : SerializableDictionaryBase<string, AssetBundleInfo>
	{
	}
}
