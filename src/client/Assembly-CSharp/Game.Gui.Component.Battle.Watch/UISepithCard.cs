using System.Collections.Generic;
using Game.Player.Currency;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	public class UISepithCard : UICardBase
	{
		[SerializeField]
		private List<SepithLabel> _sepithLabels = new List<SepithLabel>();

		protected override void OnAwake()
		{
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnDataUpdate()
		{
			for (int i = 0; i < _sepithLabels.Count; i++)
			{
				_sepithLabels[i].Label.text = GetSepith(_sepithLabels[i].Type);
			}
		}

		private string GetSepith(CurrencyType type)
		{
			if (base.Visible)
			{
				return base.Role.DropSepith.GetSepith(type).ToString();
			}
			return base.UnknownString;
		}
	}
}
