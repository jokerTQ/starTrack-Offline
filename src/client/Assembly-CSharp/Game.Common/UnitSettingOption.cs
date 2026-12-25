namespace Game.Common
{
	public class UnitSettingOption
	{
		public delegate bool ClickCondition();

		public string key;

		public object value;

		public UnitSettingOption(string key, object value)
		{
			this.key = key;
			this.value = value;
		}

		public static UnitSettingOption Click(ClickCondition clickCondition)
		{
			return new UnitSettingOption("click_condition", clickCondition);
		}

		public static UnitSettingOption IgnoreEnd()
		{
			return new UnitSettingOption("ignore_end", string.Empty);
		}

		public static UnitSettingOption DefaultToggle()
		{
			return new UnitSettingOption("default_toggle", true);
		}

		public static UnitSettingOption Param<T>(string key, params T[] args)
		{
			return new ParamUnitSettingOption<T>(key, args);
		}

		public static UnitSettingOption ParamInt(params int[] args)
		{
			return Param("int_param", args);
		}

		public static UnitSettingOption ParamString(params string[] args)
		{
			return Param("string_param", args);
		}

		public static UnitSettingOption TextFormatParam(params string[] args)
		{
			return Param("format_param", args);
		}

		public static UnitSettingOption FindOption(UnitSettingOption[] options, string key)
		{
			if (options == null)
			{
				return null;
			}
			foreach (UnitSettingOption unitSettingOption in options)
			{
				if (unitSettingOption.key == key)
				{
					return unitSettingOption;
				}
			}
			return null;
		}

		public static T FindOption<T>(UnitSettingOption[] options, string key) where T : UnitSettingOption
		{
			UnitSettingOption unitSettingOption = FindOption(options, key);
			if (unitSettingOption == null)
			{
				return (T)null;
			}
			return (T)unitSettingOption;
		}
	}
}
