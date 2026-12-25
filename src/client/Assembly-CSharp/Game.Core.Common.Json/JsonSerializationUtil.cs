using System;
using Newtonsoft.Json;
using TitanUtil;

namespace Game.Core.Common.Json
{
	public static class JsonSerializationUtil
	{
		public static bool DeserializeObject<T>(string json, ref T obj)
		{
			return Deserialize(json, ref obj, (JsonSerializerSettings)null, (JsonConverter[])null);
		}

		public static bool DeserializeObject<T>(string json, ref T obj, JsonSerializerSettings settings)
		{
			return Deserialize(json, ref obj, settings, (JsonConverter[])null);
		}

		public static bool DeserializeObject<T>(string json, ref T obj, params JsonConverter[] converters)
		{
			return Deserialize(json, ref obj, null, converters);
		}

		private static bool Deserialize<T>(string json, ref T obj, JsonSerializerSettings settings, params JsonConverter[] converters)
		{
			try
			{
				if (obj is IDisposable && obj is IDisposable)
				{
					(obj as IDisposable).Dispose();
				}
				obj = default(T);
				if (settings != null)
				{
					obj = JsonConvert.DeserializeObject<T>(json, settings);
				}
				else if (converters != null)
				{
					obj = JsonConvert.DeserializeObject<T>(json, converters);
				}
				else
				{
					obj = JsonConvert.DeserializeObject<T>(json);
				}
				return true;
			}
			catch (Exception ex)
			{
				Log.Error("Failed to deserialize JSON string '{0}': {1}", json, ex.ToString());
				obj = default(T);
				return false;
			}
		}
	}
}
