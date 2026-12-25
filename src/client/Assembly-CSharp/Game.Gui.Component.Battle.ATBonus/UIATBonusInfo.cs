using Game.Player.Battle;
using UnityEngine;

namespace Game.Gui.Component.Battle.ATBonus
{
	public class UIATBonusInfo : MonoBehaviour
	{
		[SerializeField]
		private UISprite _info;

		private UITweener _tween;

		private UITweener Tween
		{
			get
			{
				if (!_tween)
				{
					_tween = GetComponentInChildren<UITweener>();
				}
				return _tween;
			}
		}

		public void UpdateInfo(ATBonusData data)
		{
			SetSprite(data.Info);
			Tween.ResetToBeginning();
			Tween.Play(forward: true);
		}

		private void Awake()
		{
			SetSprite(string.Empty);
		}

		private void SetSprite(string str = "")
		{
			if ((bool)_info)
			{
				_info.spriteName = ((!(str != string.Empty)) ? "NoneSprite" : str);
				_info.MakePixelPerfect();
			}
		}
	}
}
