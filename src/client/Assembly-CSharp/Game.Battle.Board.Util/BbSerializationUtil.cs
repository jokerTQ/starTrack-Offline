using Game.Battle.Board.Data;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Battle.Board.Util
{
	public static class BbSerializationUtil
	{
		public static string Serialize(BbData data, bool indented = true)
		{
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
			jsonSerializerSettings.ContractResolver = new DictionaryEnumKeyContractResolver();
			Formatting formatting = (indented ? Formatting.Indented : Formatting.None);
			return JsonConvert.SerializeObject(data, formatting, jsonSerializerSettings);
		}

		public static BbData Deserialize(string json)
		{
			return JsonConvert.DeserializeObject<BbData>(json);
		}
	}
}
