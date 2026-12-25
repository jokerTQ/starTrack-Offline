using Game.Core.Common;
using Game.Player.Currency;
using UnityEngine;

namespace Game.Gui.Component.Battle.Result
{
	public class UISepith : MonoBehaviour
	{
		[SerializeField]
		private CurrencyType _sepith;

		[SerializeField]
		private UILabel _current;

		[SerializeField]
		private UILabel _add;

		public CurrencyType SepithType => _sepith;

		public void Init()
		{
		}

		public void SetValue(int value)
		{
			_current.text = $"{SingletonBase<PlayerCurrency>.Instance.Balance(SepithType) - value}";
			_add.text = $"+ {value}";
		}
	}
}
