namespace Game.Common.RoleProperty
{
	public class StringProperty : Property<string>
	{
		public StringProperty(string value)
		{
			base.OriginalValue = value;
			base.CurrentValue = value;
			_effectDictionary.Add(EnEffectOperand.None, new PropertyInfo<string>(float.MaxValue));
			OnUpdateCurrentValue();
		}

		protected override void OnUpdateCurrentValue()
		{
			PropertyInfo<string> propertyInfo = _effectDictionary[EnEffectOperand.None];
			base.CurrentValue = propertyInfo.Value + base.OriginalValue;
		}
	}
}
