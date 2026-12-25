using System;
using Game.Player.Currency;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	[Serializable]
	public class SepithLabel
	{
		[SerializeField]
		private CurrencyType _type;

		[SerializeField]
		private UILabel _sepithLabel;

		public CurrencyType Type => _type;

		public UILabel Label => _sepithLabel;
	}
}
