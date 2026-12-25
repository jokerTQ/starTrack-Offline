using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIEnableTween : MonoBehaviour
	{
		[SerializeField]
		private UIPlayTween[] _tweens;

		private void OnEnable()
		{
			for (int i = 0; i < _tweens.Length; i++)
			{
				_tweens[i].Play(forward: true);
			}
		}
	}
}
