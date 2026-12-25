namespace Game.Player.Battle
{
	public class BattleAttackInfoOption
	{
		public class Type
		{
			public const string ITEM = "item";
		}

		public string Key { get; private set; }

		public object Value { get; private set; }

		public BattleAttackInfoOption(string key, object value)
		{
			Key = key;
			Value = value;
		}

		public static BattleAttackInfoOption Item(bool isItem)
		{
			return new BattleAttackInfoOption("item", isItem);
		}

		public static BattleAttackInfoOption FindOption(BattleAttackInfoOption[] options, string key)
		{
			if (options == null)
			{
				return null;
			}
			foreach (BattleAttackInfoOption battleAttackInfoOption in options)
			{
				if (battleAttackInfoOption.Key == key)
				{
					return battleAttackInfoOption;
				}
			}
			return null;
		}

		public static T FindOption<T>(BattleAttackInfoOption[] options, string key)
		{
			BattleAttackInfoOption battleAttackInfoOption = FindOption(options, key);
			if (battleAttackInfoOption == null)
			{
				return default(T);
			}
			return (T)battleAttackInfoOption.Value;
		}
	}
}
