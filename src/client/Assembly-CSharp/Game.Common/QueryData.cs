using System;
using System.Collections;
using System.Collections.Generic;

namespace Game.Common
{
	public class QueryData
	{
		private Action<UnitSettingOption[]> _closeCb;

		private Action<UnitSettingOption[]> _delayCb;

		private Action<UnitSettingOption[]> _dailyNotifyCb;

		private float _delayTime;

		private int _tweenGroup = 1;

		private UnitSettingOption[] _args;

		private List<UnitSetting> _settings = new List<UnitSetting>();

		private string _dailyNotifyKey = string.Empty;

		public UnitSetting this[int i] => _settings[i];

		public Action<UnitSettingOption[]> CloseCb => _closeCb;

		public Action<UnitSettingOption[]> DelayCb => _delayCb;

		public Action<UnitSettingOption[]> DailyNotifyCb => _dailyNotifyCb;

		public float DelayTime => _delayTime;

		public UnitSettingOption[] Args => _args;

		public int TweenGroup => _tweenGroup;

		public string DailyNotifyKey => _dailyNotifyKey;

		public void AddButtonQuery(int unitUid, Action<UnitSettingOption[]> cb, params UnitSettingOption[] args)
		{
			AddQuery(unitUid, 0, string.Empty, cb, args);
		}

		public void AddButtonQuery(int unitUid, int msgId, Action<UnitSettingOption[]> cb, params UnitSettingOption[] contentArgs)
		{
			AddQuery(unitUid, msgId, string.Empty, cb, contentArgs);
		}

		public void AddButtonQuery(int unitUid, string text, Action<UnitSettingOption[]> cb, params UnitSettingOption[] contentArgs)
		{
			AddQuery(unitUid, 0, text, cb, contentArgs);
		}

		public void AddContentQuery(int unitUid, params UnitSettingOption[] args)
		{
			AddQuery(unitUid, 0, string.Empty, null, args);
		}

		public void AddContentQuery(int unitUid, int msgId, params UnitSettingOption[] args)
		{
			AddQuery(unitUid, msgId, string.Empty, null, args);
		}

		public void AddContentQuery(int unitUid, string text, params UnitSettingOption[] args)
		{
			AddQuery(unitUid, 0, text, null, args);
		}

		public void AddQuery(int unitUid, int msgId, string text, Action<UnitSettingOption[]> cb, params UnitSettingOption[] args)
		{
			UnitSetting unitSetting = new UnitSetting();
			unitSetting.unitUid = unitUid;
			unitSetting.msgId = msgId;
			unitSetting.cb = cb;
			unitSetting.args = args;
			unitSetting.text = text;
			AddQuery(unitSetting);
		}

		public void AddQuery(UnitSetting setting)
		{
			_settings.Add(setting);
		}

		public IEnumerator GetEnumerator()
		{
			return _settings.GetEnumerator();
		}

		public void SetArgs(UnitSettingOption[] args)
		{
			_args = args;
		}

		public void SetCloseCb(Action<UnitSettingOption[]> cb)
		{
			_closeCb = cb;
		}

		public void SetDelay(float time, Action<UnitSettingOption[]> cb)
		{
			_delayTime = time;
			_delayCb = cb;
		}

		public void SetTweenGroup(int num)
		{
			_tweenGroup = num;
		}

		public void SetDailyNotify(string key, Action<UnitSettingOption[]> cb)
		{
			_dailyNotifyKey = key;
			_dailyNotifyCb = cb;
		}
	}
}
