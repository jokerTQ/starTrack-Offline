using System.Collections.Generic;
using Newtonsoft.Json;

namespace Game.Battle.Board.Data
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class BbData
	{
		[JsonProperty]
		public Dictionary<int, BbLayerData> layers = new Dictionary<int, BbLayerData>();

		[JsonProperty]
		public Dictionary<int, BbLayoutData> layouts = new Dictionary<int, BbLayoutData>();

		public BbLayerData GetLayer(int layoutId, BbLayerKind kind, int layerId)
		{
			BbLayerData value = null;
			if (!layouts.TryGetValue(layoutId, out var value2))
			{
				return value;
			}
			List<int> value3 = null;
			if (!value2.layers.TryGetValue(kind, out value3))
			{
				return value;
			}
			if (!value3.Contains(layerId))
			{
				return value;
			}
			layers.TryGetValue(layerId, out value);
			return value;
		}

		public Dictionary<int, BbLayerData> GetLayers(int layoutId, BbLayerKind kind)
		{
			Dictionary<int, BbLayerData> dictionary = new Dictionary<int, BbLayerData>();
			if (!layouts.TryGetValue(layoutId, out var value))
			{
				return dictionary;
			}
			List<int> value2 = null;
			if (!value.layers.TryGetValue(kind, out value2))
			{
				return dictionary;
			}
			for (int i = 0; i < value2.Count; i++)
			{
				int key = value2[i];
				BbLayerData value3 = null;
				if (layers.TryGetValue(key, out value3))
				{
					dictionary[key] = value3;
				}
			}
			return dictionary;
		}
	}
}
