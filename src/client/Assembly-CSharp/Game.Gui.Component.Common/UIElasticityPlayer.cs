using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIElasticityPlayer : MonoBehaviour
	{
		public UIElasticity[] UIE;

		public int UIENumber;

		public void Play()
		{
			if (UIE[UIENumber] != null)
			{
				UIE[UIENumber].Play();
			}
		}
	}
}
