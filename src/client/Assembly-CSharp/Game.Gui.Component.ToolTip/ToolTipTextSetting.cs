using System;
using System.Collections.Generic;

namespace Game.Gui.Component.ToolTip
{
	[Serializable]
	public class ToolTipTextSetting
	{
		public ToolTipTypeSetting TypeSetting;

		public List<ToolTipParamSetting> ParamSettings;
	}
}
