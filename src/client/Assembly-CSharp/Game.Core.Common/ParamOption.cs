using System;
using System.Collections.Generic;
using System.Linq;
using TitanUtil;

namespace Game.Core.Common
{
	public class ParamOption
	{
		public static readonly ParamOption DEFAULT = new ParamOption(string.Empty, null);

		private string _key;

		private object _value;

		private ParamOption(string key, object value)
		{
			_key = key;
			_value = value;
		}

		public static ParamOption Create<T>(string key, T value)
		{
			return new ParamOption(key, value);
		}

		public static bool TryGetValue<T>(Dictionary<string, ParamOption> mapOptions, string key, out T value)
		{
			try
			{
				ParamOption value2 = null;
				mapOptions.TryGetValue(key, out value2);
				value = (T)value2.GetValue();
				return true;
			}
			catch (Exception ex)
			{
				Log.Warn("ParamOption TryGetValue Fail, Msg => {0}", ex.Message);
				value = default(T);
				return false;
			}
		}

		public static bool TryGetValue<T>(ParamOption[] options, string key, out T value)
		{
			try
			{
				ParamOption paramOption = FindOption(options, key);
				value = (T)paramOption.GetValue();
				return true;
			}
			catch (Exception ex)
			{
				Log.Warn("ParamOption TryGetValue Fail, Msg => {0}", ex.Message);
				value = default(T);
				return false;
			}
		}

		public static T FindOption<T>(ParamOption[] options, string key) where T : ParamOption
		{
			ParamOption paramOption = FindOption(options, key);
			if (paramOption == null)
			{
				return (T)null;
			}
			return (T)paramOption;
		}

		public static ParamOption FindOption(ParamOption[] options, string key)
		{
			if (options == null)
			{
				return null;
			}
			foreach (ParamOption paramOption in options)
			{
				if (paramOption.GetKey() == key)
				{
					return paramOption;
				}
			}
			return null;
		}

		public static Dictionary<string, ParamOption> ToDictionary(ParamOption[] options)
		{
			return options?.ToDictionary((ParamOption x) => x.GetKey());
		}

		public string GetKey()
		{
			return _key;
		}

		public object GetValue()
		{
			return _value;
		}
	}
}
