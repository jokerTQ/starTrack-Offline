using Game.Gui.Component.Cabin.Components;
using UnityEngine;

namespace Game.Gui.Component.Production.Detail
{
	public class UIRecipeRequirmentLabel : UIRequirmentLabel
	{
		[SerializeField]
		private UILabel countLabel;

		public override void SetText(string name, int requirNum, long havingNum, int id = -1)
		{
			label.text = name;
			if (havingNum >= requirNum)
			{
				countLabel.text = $"[00FF00]{havingNum.ToString()}[-]/{requirNum.ToString()}";
			}
			else
			{
				countLabel.text = $"[FA4468]{havingNum.ToString()}[-]/{requirNum.ToString()}";
			}
			Show();
		}
	}
}
