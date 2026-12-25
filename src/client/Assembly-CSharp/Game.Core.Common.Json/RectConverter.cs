using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.Core.Common.Json
{
	public sealed class RectConverter : JsonConverter
	{
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			if (value != null)
			{
				Rect rect = (Rect)value;
				writer.WriteStartObject();
				writer.WritePropertyName("x");
				serializer.Serialize(writer, rect.x);
				writer.WritePropertyName("y");
				serializer.Serialize(writer, rect.y);
				writer.WritePropertyName("width");
				serializer.Serialize(writer, rect.width);
				writer.WritePropertyName("height");
				serializer.Serialize(writer, rect.height);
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
			float left = (float)serializer.Deserialize(reader, typeof(float));
			reader.Read();
			reader.Read();
			float top = (float)serializer.Deserialize(reader, typeof(float));
			reader.Read();
			reader.Read();
			float width = (float)serializer.Deserialize(reader, typeof(float));
			reader.Read();
			reader.Read();
			float height = (float)serializer.Deserialize(reader, typeof(float));
			reader.Read();
			return new Rect(left, top, width, height);
		}

		public override bool CanConvert(System.Type objectType)
		{
			return objectType == typeof(Rect);
		}
	}
}
