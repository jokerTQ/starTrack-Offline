namespace Game.Common
{
	public class ParamUnitSettingOption<T> : UnitSettingOption
	{
		public T[] paramLists;

		public ParamUnitSettingOption(string key, params T[] args)
			: base(key, args)
		{
			base.key = key;
			paramLists = args;
		}
	}
}
