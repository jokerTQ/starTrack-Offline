using System;
using Game.Core.Gui.Panel;
using UnityEngine;

namespace Game.Avg
{
	public abstract class AvgPanelBase : PanelBase
	{
		protected string _prefKey = "switch_lang_TW";

		public bool IsPlayDone;

		public abstract AvgTemplate TemplateType { get; }

		public bool SwitchTWVersion
		{
			get
			{
				if (PlayerPrefs.HasKey(_prefKey))
				{
					int @int = PlayerPrefs.GetInt(_prefKey);
					return Convert.ToBoolean(@int);
				}
				PlayerPrefs.SetInt(_prefKey, 0);
				return false;
			}
			set
			{
				PlayerPrefs.SetInt(_prefKey, Convert.ToInt32(value));
			}
		}
	}
}
