using System;
using UnityEngine;

namespace Game.Gui.Component.Battle.SelectMenu
{
	public class UISelectMenuCtrl : MonoBehaviour
	{
		[SerializeField]
		private UIPlayTween _playIn;

		[SerializeField]
		private UIPlayTween _playOut;

		public Action OnClickCB { get; set; }

		public void PlayIn()
		{
			_playOut.Stop();
			_playIn.Play(forward: true);
		}

		public void PlayOut()
		{
			_playIn.Stop();
			_playOut.Play(forward: true);
		}

		public void OnUIClick()
		{
			if (OnClickCB != null)
			{
				OnClickCB();
			}
		}
	}
}
