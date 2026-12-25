using System;
using Defines;
using Game.Common.Setting;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using UnityEngine;

public sealed class LangSetting : SettingBase
{
	private enum State
	{
		Unknown,
		Lock,
		Auto
	}

	private const string _KEY_CURR = "CurrLang";

	private const string _KEY_MODIFY = "ModifyLang";

	private const int _IGNORE_VALUE = 0;

	private const E_Lang _AUTO_DEFAULT_LANG = E_Lang.Cn;

	private State _state;

	private E_Lang _curr;

	public E_Lang Curr
	{
		get
		{
			return _curr;
		}
		set
		{
			if (_state == State.Unknown)
			{
				Reset();
			}
			if (_state != State.Lock)
			{
				_curr = value;
				SetIntValue("CurrLang", (int)_curr, GetSettingType());
			}
		}
	}

	private E_Lang GetDefault()
	{
		ConfigVersion configVersion = null;
		configVersion = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigVersion>();
		return configVersion.Lang;
	}

	public E_Lang GetModify()
	{
		if (_state != State.Auto)
		{
			return _curr;
		}
		int intValue = GetIntValue("ModifyLang");
		if (intValue != 0 && Enum.IsDefined(typeof(E_Lang), intValue))
		{
			return (E_Lang)intValue;
		}
		return _curr;
	}

	public void SetModify(E_Lang value)
	{
		if (_state == State.Auto)
		{
			SetIntValue("ModifyLang", (int)value, GetSettingType());
		}
	}

	public void Reset()
	{
		_curr = GetDefault();
		_state = ((_curr != 0) ? State.Lock : State.Auto);
		if (_state == State.Lock)
		{
			return;
		}
		if (_curr == E_Lang.Auto)
		{
			_curr = E_Lang.Cn;
		}
		int intValue = GetIntValue("CurrLang");
		int intValue2 = GetIntValue("ModifyLang");
		bool flag = false;
		if (intValue2 != 0 && intValue2 != intValue)
		{
			if (Enum.IsDefined(typeof(E_Lang), intValue2))
			{
				SetIntValue("CurrLang", intValue2, GetSettingType());
				_curr = (E_Lang)intValue2;
				flag = true;
			}
			SetIntValue("ModifyLang", 0, GetSettingType());
		}
		if (flag)
		{
			return;
		}
		if (intValue != 0 && Enum.IsDefined(typeof(E_Lang), intValue))
		{
			_curr = (E_Lang)intValue;
			return;
		}
		switch (Application.systemLanguage)
		{
		case SystemLanguage.Chinese:
		{
			bool flag2 = false;
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("java.util.Locale"))
			{
				if (androidJavaClass != null)
				{
					using (AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getDefault", new object[0]))
					{
						if (androidJavaObject != null)
						{
							flag2 = androidJavaObject.Call<string>("getCountry", new object[0]) == "CN";
						}
					}
				}
			}
			_curr = (flag2 ? E_Lang.Cn : E_Lang.Zh);
			break;
		}
		case SystemLanguage.Japanese:
			_curr = E_Lang.Jp;
			break;
		}
	}

	public void Delete()
	{
		DeleteKey("CurrLang");
		DeleteKey("ModifyLang");
	}

	public bool AllowModify()
	{
		return _state == State.Auto;
	}

	public override SettingType GetSettingType()
	{
		return SettingType.LangSetting;
	}
}
