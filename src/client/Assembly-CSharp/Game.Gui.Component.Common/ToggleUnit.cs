using Game.Common;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class ToggleUnit : MonoBehaviour, IElementUnit
	{
		public void Launch(UnitSetting setting)
		{
		}

		public void Init(ElementCtrlHolder holder)
		{
		}

		public void Close(UnitSetting setting)
		{
			if (UnitSettingOption.FindOption(setting.args, "default_toggle") != null)
			{
				GetComponent<UIToggle>().value = true;
			}
		}
	}
}
