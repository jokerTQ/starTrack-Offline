using UnityEngine;

namespace Game.Gui.Component.Cabin.Bridge.Generic
{
	public class UIDoubleValueLabel : MonoBehaviour
	{
		[SerializeField]
		private UILabel curValueLabel;

		[SerializeField]
		private UILabel totalValueLabel;

		public void SetValue(int curValue, int totalValue)
		{
			SetValue(curValue.ToString(), totalValue.ToString());
		}

		public void SetValue(string curValue, string totalValue)
		{
			curValueLabel.text = curValue;
			totalValueLabel.text = totalValue;
		}
	}
}
