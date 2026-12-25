using System;
using UnityEngine;

namespace Game.Gui.Component.ToolTip
{
	[Serializable]
	public class ToolTipParamSetting
	{
		public ToolTipTextParamType Type;

		[Multiline]
		public string Value;
	}
}
