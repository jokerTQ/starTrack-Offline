using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.Core.Common.Json
{
	public sealed class Vector3Converter : JsonConverter
	{
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			if (value != null)
			{
				Vector3 vector = (Vector3)value;
				writer.WriteStartObject();
				writer.WritePropertyName("x");
				serializer.Serialize(writer, vector.x);
				writer.WritePropertyName("y");
				serializer.Serialize(writer, vector.y);
				writer.WritePropertyName("z");
				serializer.Serialize(writer, vector.z);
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
			reader.Read();
			float z = (float)serializer.Deserialize(reader, typeof(float));
			reader.Read();
			return new Vector3(x, y, z);
		}

		public override bool CanConvert(System.Type objectType)
		{
			return objectType == typeof(Vector3);
		}
	}
}
