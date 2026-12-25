using System;
using Game.Core.Common.Type;
using Newtonsoft.Json;

namespace Game.Core.Common.Json
{
	public sealed class IntVector2Converter : JsonConverter
	{
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			if (value != null)
			{
				IntVector2 intVector = (IntVector2)value;
				writer.WriteStartObject();
				writer.WritePropertyName("x");
				serializer.Serialize(writer, intVector.x);
				writer.WritePropertyName("y");
				serializer.Serialize(writer, intVector.y);
				writer.WriteEndObject();
			}
		}

		public override object ReadJson(JsonReader reader, System.Type objectType, object existingValue, JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.None)
			{
				return null;
			}
			reader.Read();
			reader.Read();
			float num = (float)serializer.Deserialize(reader, typeof(float));
			reader.Read();
			reader.Read();
			float num2 = (float)serializer.Deserialize(reader, typeof(float));
			reader.Read();
			return new IntVector2((int)num, (int)num2);
		}

		public override bool CanConvert(System.Type objectType)
		{
			return objectType == typeof(IntVector2);
		}
	}
}
