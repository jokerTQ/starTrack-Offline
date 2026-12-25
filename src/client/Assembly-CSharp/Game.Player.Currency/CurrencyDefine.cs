using System.Collections.Generic;

namespace Game.Player.Currency
{
	public static class CurrencyDefine
	{
		private sealed class CurrencySetting
		{
			public long maxBalance;

			public long maxDepositAmount;

			public long maxWithdrawAmount;
		}

		private static readonly Dictionary<CurrencyType, CurrencySetting> _CURRENCY_SETTING = new Dictionary<CurrencyType, CurrencySetting>(CurrencyTypeComparer.CommInst)
		{
			{
				CurrencyType.Cash,
				new CurrencySetting
				{
					maxBalance = 99999999L,
					maxDepositAmount = 99999999L,
					maxWithdrawAmount = 99999999L
				}
			},
			{
				CurrencyType.Mira,
				new CurrencySetting
				{
					maxBalance = 999999999L,
					maxDepositAmount = 999999999L,
					maxWithdrawAmount = 999999999L
				}
			},
			{
				CurrencyType.SepithEarth,
				new CurrencySetting
				{
					maxBalance = 9999999L,
					maxDepositAmount = 9999999L,
					maxWithdrawAmount = 9999999L
				}
			},
			{
				CurrencyType.SepithWater,
				new CurrencySetting
				{
					maxBalance = 9999999L,
					maxDepositAmount = 9999999L,
					maxWithdrawAmount = 9999999L
				}
			},
			{
				CurrencyType.SepithFire,
				new CurrencySetting
				{
					maxBalance = 9999999L,
					maxDepositAmount = 9999999L,
					maxWithdrawAmount = 9999999L
				}
			},
			{
				CurrencyType.SepithWind,
				new CurrencySetting
				{
					maxBalance = 9999999L,
					maxDepositAmount = 9999999L,
					maxWithdrawAmount = 9999999L
				}
			},
			{
				CurrencyType.SepithTime,
				new CurrencySetting
				{
					maxBalance = 9999999L,
					maxDepositAmount = 9999999L,
					maxWithdrawAmount = 9999999L
				}
			},
			{
				CurrencyType.SepithSpace,
				new CurrencySetting
				{
					maxBalance = 9999999L,
					maxDepositAmount = 9999999L,
					maxWithdrawAmount = 9999999L
				}
			},
			{
				CurrencyType.SepithMirage,
				new CurrencySetting
				{
					maxBalance = 9999999L,
					maxDepositAmount = 9999999L,
					maxWithdrawAmount = 9999999L
				}
			},
			{
				CurrencyType.Friendship,
				new CurrencySetting
				{
					maxBalance = 9999999L,
					maxDepositAmount = 9999999L,
					maxWithdrawAmount = 9999999L
				}
			},
			{
				CurrencyType.GuildPoints,
				new CurrencySetting
				{
					maxBalance = 9999999L,
					maxDepositAmount = 9999999L,
					maxWithdrawAmount = 9999999L
				}
			},
			{
				CurrencyType.ColosseumPoints,
				new CurrencySetting
				{
					maxBalance = 9999999L,
					maxDepositAmount = 9999999L,
					maxWithdrawAmount = 9999999L
				}
			}
		};

		public static long GetMaxBalance(CurrencyType type)
		{
			return (!_CURRENCY_SETTING.ContainsKey(type)) ? 0 : _CURRENCY_SETTING[type].maxBalance;
		}

		public static long GetMaxDepositAmount(CurrencyType type)
		{
			return (!_CURRENCY_SETTING.ContainsKey(type)) ? 0 : _CURRENCY_SETTING[type].maxDepositAmount;
		}

		public static long GetMaxWithdrawAmount(CurrencyType type)
		{
			return (!_CURRENCY_SETTING.ContainsKey(type)) ? 0 : _CURRENCY_SETTING[type].maxWithdrawAmount;
		}
	}
}
