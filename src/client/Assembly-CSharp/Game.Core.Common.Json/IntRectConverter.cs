using System;
using Game.Core.Common.Type;
using Newtonsoft.Json;

namespace Game.Core.Common.Json
{
	public sealed class IntRectConverter : JsonConverter
	{
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			if (value != null)
			{
				IntRect intRect = (IntRect)value;
				writer.WriteStartObject();
				writer.WritePropertyName("x");
				serializer.Serialize(writer, intRect.x);
				writer.WritePropertyName("y");
				serializer.Serialize(writer, intRect.y);
				writer.WritePropertyName("width");
				serializer.Serialize(writer, intRect.width);
				writer.WritePropertyName("height");
				serializer.Serialize(writer, intRect.height);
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
			reader.Read();
			float num3 = (float)serializer.Deserialize(reader, typeof(float));
			reader.Read();
			reader.Read();
			float num4 = (float)serializer.Deserialize(reader, typeof(float));
			reader.Read();
			return new IntRect((int)num, (int)num2, (int)num3, (int)num4);
		}

		public override bool CanConvert(System.Type objectType)
		{
			return objectType == typeof(IntRect);
		}
	}
}
