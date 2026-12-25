using UnityEngine;

namespace Game.Gui.Component.Cabin.Bridge.Upgrade
{
	public class UICurrencyLabel : MonoBehaviour
	{
		[SerializeField]
		private UILabel curNumLabel;

		[SerializeField]
		private UILabel requirNumLabel;

		public void SetValue(long requirNum, long curNum)
		{
			curNumLabel.text = curNum.ToString();
			requirNumLabel.text = requirNum.ToString();
			if (curNum < requirNum)
			{
				requirNumLabel.color = Color.red;
			}
			else if (requirNum == 0L)
			{
				requirNumLabel.color = Color.gray;
			}
			else
			{
				requirNumLabel.color = Color.green;
			}
		}
	}
}
