using UnityEngine;

namespace TitanConsole
{
	public class ConsoleNGUISuggestion : MonoBehaviour
	{
		public UILabel label;

		public void ShowSuggestion(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				base.gameObject.SetActive(value: false);
				return;
			}
			base.gameObject.SetActive(value: true);
			label.text = s;
		}
	}
}
