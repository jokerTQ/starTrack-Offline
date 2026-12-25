using System;
using Game.Player.Common;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	[Serializable]
	public sealed class UIElementSetting
	{
		[SerializeField]
		public ElementType type;

		[SerializeField]
		public int iconId;

		[SerializeField]
		public int textId;
	}
}
