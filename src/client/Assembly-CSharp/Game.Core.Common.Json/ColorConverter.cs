using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.Core.Common.Json
{
	public sealed class ColorConverter : JsonConverter
	{
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			if (value != null)
			{
				Color color = (Color)value;
				writer.WriteStartObject();
				writer.WritePropertyName("r");
				serializer.Serialize(writer, color.r);
				writer.WritePropertyName("g");
				serializer.Serialize(writer, color.g);
				writer.WritePropertyName("b");
				serializer.Serialize(writer, color.b);
				writer.WritePropertyName("a");
				serializer.Serialize(writer, color.a);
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
			float r = (float)serializer.Deserialize(reader, typeof(float));
			reader.Read();
			reader.Read();
			float g = (float)serializer.Deserialize(reader, typeof(float));
			reader.Read();
			reader.Read();
			float b = (float)serializer.Deserialize(reader, typeof(float));
			reader.Read();
			reader.Read();
			float a = (float)serializer.Deserialize(reader, typeof(float));
			reader.Read();
			return new Color(r, g, b, a);
		}

		public override bool CanConvert(System.Type objectType)
		{
			return objectType == typeof(Color);
		}
	}
}
