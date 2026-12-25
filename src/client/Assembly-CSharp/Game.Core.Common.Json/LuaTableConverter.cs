using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace Game.Core.Common.Json
{
	public class LuaTableConverter : JsonConverter
	{
		public override bool CanRead => true;

		public override bool CanWrite => false;

		public override bool CanConvert(System.Type objectType)
		{
			return !objectType.IsValueType;
		}

		public override object ReadJson(JsonReader reader, System.Type objectType, object existingValue, JsonSerializer serializer)
		{
			JsonContract jsonContract = serializer.ContractResolver.ResolveContract(objectType);
			object obj = jsonContract.DefaultCreator();
			List<KeyValuePair<System.Type, System.Type>> dictionaryKeyValueTypes = GetDictionaryKeyValueTypes(objectType);
			if (dictionaryKeyValueTypes.Count == 0)
			{
				PopulateObject(reader, serializer, obj);
			}
			else if (dictionaryKeyValueTypes.Count == 1)
			{
				PopulateDictionary(reader, serializer, obj, dictionaryKeyValueTypes[0].Key, dictionaryKeyValueTypes[0].Value);
			}
			return obj;
		}

		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			throw new NotImplementedException();
		}

		private List<KeyValuePair<System.Type, System.Type>> GetDictionaryKeyValueTypes(System.Type type)
		{
			List<KeyValuePair<System.Type, System.Type>> list = new List<KeyValuePair<System.Type, System.Type>>();
			List<System.Type> list2 = new List<System.Type>();
			if (type.IsInterface)
			{
				list2.Add(type);
			}
			list2.AddRange(type.GetInterfaces());
			foreach (System.Type item in list2)
			{
				if (item.IsGenericType && item.GetGenericTypeDefinition() == typeof(IDictionary<, >))
				{
					System.Type[] genericArguments = item.GetGenericArguments();
					if (genericArguments.Length == 2)
					{
						list.Add(new KeyValuePair<System.Type, System.Type>(genericArguments[0], genericArguments[1]));
					}
				}
			}
			return list;
		}

		private bool PopulateObject(JsonReader reader, JsonSerializer serializer, object target)
		{
			if (reader.TokenType == JsonToken.StartArray)
			{
				JArray jArray = JArray.Load(reader);
				if (jArray.Count != 0)
				{
					throw new Exception($"Populating '{target.GetType()}' type from JSON array is not supported");
				}
				return true;
			}
			if (reader.TokenType == JsonToken.StartObject)
			{
				serializer.Populate(reader, target);
				return true;
			}
			return false;
		}

		private void PopulateDictionary(JsonReader reader, JsonSerializer serializer, object target, System.Type kType, System.Type vType)
		{
			IDictionary dictionary = (IDictionary)target;
			if (reader.TokenType == JsonToken.StartArray)
			{
				JArray jArray = JArray.Load(reader);
				for (int i = 0; i < jArray.Count; i++)
				{
					JToken jToken = jArray[i];
					if (!IsEmptyToken(jToken))
					{
						object key = ((!kType.IsEnum) ? Convert.ChangeType(i + 1, kType) : Enum.Parse(kType, (i + 1).ToString()));
						object value = jToken.ToObject(vType);
						dictionary.Add(key, value);
					}
				}
			}
			else if (reader.TokenType == JsonToken.StartObject)
			{
				serializer.Populate(reader, dictionary);
			}
		}

		private bool IsEmptyToken(JToken token)
		{
			return token == null || token.Type == JTokenType.Null;
		}
	}
}
