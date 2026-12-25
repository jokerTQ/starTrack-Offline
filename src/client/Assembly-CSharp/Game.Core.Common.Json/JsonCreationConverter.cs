using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Game.Core.Common.Json
{
	public abstract class JsonCreationConverter<T> : JsonConverter
	{
		protected abstract T Create(System.Type objectType, JObject jsonObject);

		public override bool CanConvert(System.Type objectType)
		{
			return typeof(T).IsAssignableFrom(objectType);
		}

		public override object ReadJson(JsonReader reader, System.Type objectType, object existingValue, JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.Null)
			{
				return null;
			}
			JObject jObject = JObject.Load(reader);
			T val = Create(objectType, jObject);
			serializer.Populate(jObject.CreateReader(), val);
			return val;
		}

		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			throw new NotImplementedException();
		}
	}
}
