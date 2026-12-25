using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.Core.Common.Json
{
	public sealed class Vector2Converter : JsonConverter
	{
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			if (value != null)
			{
				Vector2 vector = (Vector2)value;
				writer.WriteStartObject();
				writer.WritePropertyName("x");
				serializer.Serialize(writer, vector.x);
				writer.WritePropertyName("y");
				serializer.Serialize(writer, vector.y);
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
			float x = (float)serializer.Deserialize(reader, typeof(float));
			reader.Read();
			reader.Read();
			float y = (float)serializer.Deserialize(reader, typeof(float));
			reader.Read();
			return new Vector2(x, y);
		}

		public override bool CanConvert(System.Type objectType)
		{
			return objectType == typeof(Vector2);
		}
	}
}
