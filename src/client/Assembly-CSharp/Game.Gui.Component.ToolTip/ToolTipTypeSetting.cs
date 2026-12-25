using System;
using UnityEngine;

namespace Game.Gui.Component.ToolTip
{
	[Serializable]
	public class ToolTipTypeSetting
	{
		public ToolTipTextType Type;

		[Multiline]
		public string Value;
	}
}
