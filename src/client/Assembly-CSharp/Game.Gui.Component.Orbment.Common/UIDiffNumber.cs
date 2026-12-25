using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public sealed class UIDiffNumber : MonoBehaviour
	{
		public enum DiffType
		{
			None,
			Equal,
			Larger,
			Lesser
		}

		private class DiffTypeComparer : IEqualityComparer<DiffType>
		{
			private static DiffTypeComparer _inst;

			internal static DiffTypeComparer CommInst
			{
				get
				{
					if (_inst == null)
					{
						_inst = new DiffTypeComparer();
					}
					return _inst;
				}
			}

			public bool Equals(DiffType x, DiffType y)
			{
				return x == y;
			}

			public int GetHashCode(DiffType x)
			{
				return (int)x;
			}
		}

		[Serializable]
		public sealed class DiffSetting
		{
			[SerializeField]
			public DiffType type;

			[SerializeField]
			public Color color = Color.white;

			[SerializeField]
			public string prefix = string.Empty;
		}

		[SerializeField]
		private UILabel _label;

		[SerializeField]
		private DiffSetting[] _settings;

		private Dictionary<DiffType, DiffSetting> _settingLookup;

		private Dictionary<DiffType, DiffSetting> SettingLookup
		{
			get
			{
				if (_settingLookup == null)
				{
					_settingLookup = new Dictionary<DiffType, DiffSetting>(DiffTypeComparer.CommInst);
					for (int i = 0; i < _settings.Length; i++)
					{
						_settingLookup[_settings[i].type] = _settings[i];
					}
				}
				return _settingLookup;
			}
		}

		public int Diff(int v1, int v2)
		{
			return (int)Diff((double)v1, (double)v2);
		}

		public long Diff(long v1, long v2)
		{
			return (long)Diff((double)v1, (double)v2);
		}

		public float Diff(float v1, float v2)
		{
			return (float)Diff((double)v1, (double)v2);
		}

		public double Diff(double v1, double v2)
		{
			double num = v2 - v1;
			DiffType diffType = DiffType.None;
			diffType = ((num > 0.0) ? DiffType.Larger : ((!(num < 0.0)) ? DiffType.Equal : DiffType.Lesser));
			if (SettingLookup.TryGetValue(diffType, out var value))
			{
				_label.color = value.color;
				_label.text = value.prefix + Math.Abs(num);
			}
			return num;
		}
	}
}
