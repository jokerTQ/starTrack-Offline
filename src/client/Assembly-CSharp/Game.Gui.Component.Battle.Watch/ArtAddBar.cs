using System;
using Game.Gui.Component.Common.Bar;
using Game.Player.Common;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	[Serializable]
	public class ArtAddBar
	{
		[SerializeField]
		private ElementType _type;

		[SerializeField]
		private UIBar _bar;

		[SerializeField]
		private UILabel _label;

		public ElementType Type => _type;

		public UIBar Bar => _bar;

		public UILabel Label => _label;
	}
}
